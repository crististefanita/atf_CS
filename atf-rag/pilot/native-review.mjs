import { basename, dirname } from 'node:path';
import { fileDigest, inventory, regularFile } from './review-inputs.mjs';

export const nativeOptions = { assembly: { type: 'string' }, engine: { type: 'string' }, trx: { type: 'string' } };

export async function prepareNative(options, root, evidence, runtime, runProgram) {
  if (!options.assembly || !options.trx || !['playwright', 'selenium'].includes(options.engine)) {
    throw new Error('Supply --assembly, --trx and --engine playwright or selenium.');
  }
  const assembly = await regularFile(options.assembly);
  if (basename(assembly) !== 'Atf.Governance.dll') throw new Error('Use the built Atf.Governance.dll.');
  const directory = dirname(assembly);
  const trx = await regularFile(options.trx);
  const scope = 'ORIGINAL_RUN';
  const invoke = args => runProgram(runtime, [assembly, ...args], root);
  return {
    policy: ['atf-governance/src/main/NativeRunEvidence.cs'],
    selection: { command: '--verify-run', engine: options.engine, scope },
    excluded: [directory],
    evidence: async () => ({ trx: [trx, await fileDigest(trx)] }),
    fingerprint: async () => ({ assembly, files: await inventory(directory) }),
    retrieve: async query => {
      const result = await invoke(['--retrieve', query]);
      if (result.exitCode) throw new Error('PILOT-NATIVE-RETRIEVAL: Check the .NET retrieval command.');
      const receipt = JSON.parse(result.stdout);
      if (receipt.status !== 'ADVISORY') throw new Error('Expected the native advisory citation format.');
      return receipt;
    },
    verify: async () => {
      const result = await invoke(['--verify-run', options.engine, evidence, trx]);
      const stdout = result.stdout.trim();
      if (result.exitCode === 0 && stdout === 'PASSED: original Shop application evidence') {
        return { verdict: 'PASS', exitCode: 0, scope, findings: 0 };
      }
      if (result.exitCode === 1 && stdout === 'FAILED: repair current Shop evidence') {
        return { verdict: 'BLOCKED', exitCode: 1, scope, findings: result.stderr.trim().split(/\r?\n/).filter(Boolean).length };
      }
      throw new Error('PILOT-NATIVE-VERDICT: Expected the original run evidence verdict.');
    },
  };
}
