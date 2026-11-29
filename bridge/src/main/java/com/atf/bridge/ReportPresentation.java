package com.atf.bridge;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.HexFormat;
import java.util.regex.Pattern;

/** Append one owned geometry profile; never rewrite published evidence, scripts or styles. */
final class ReportPresentation {
    private static final String MARKER = "<style id=\"atf-consumer-responsive\"";
    private ReportPresentation() { }

    private static String profile() throws IOException {
        try (var stream = ReportPresentation.class.getResourceAsStream("extent-responsive.css")) {
            if (stream == null) throw new IOException("REPORT-PRESENTATION: restore the packaged responsive profile");
            return new String(stream.readAllBytes(), StandardCharsets.UTF_8);
        }
    }
    private static String digest(String original) {
        try { return HexFormat.of().formatHex(MessageDigest.getInstance("SHA-256").digest(original.getBytes(StandardCharsets.UTF_8))); }
        catch (NoSuchAlgorithmException unavailable) { throw new IllegalStateException("SHA-256 is required", unavailable); }
    }
    static void apply(Path report) {
        try {
            String original = Files.readString(report), boundary = "</head>";
            if (original.contains(MARKER) || original.indexOf(boundary) < 0 || original.indexOf(boundary) != original.lastIndexOf(boundary))
                throw new IOException("REPORT-PRESENTATION: exactly one original head and no prior consumer profile are required");
            Path temporary = Files.createTempFile(report.getParent(), "extent-presentation-", ".tmp");
            try {
                String addition = MARKER + " data-atf-original-sha256=\"" + digest(original) + "\">" + profile() + "</style>";
                Files.writeString(temporary, original.replace(boundary, addition + boundary));
                try { Files.move(temporary, report, StandardCopyOption.ATOMIC_MOVE, StandardCopyOption.REPLACE_EXISTING); }
                catch (AtomicMoveNotSupportedException unsupported) { Files.move(temporary, report, StandardCopyOption.REPLACE_EXISTING); }
            } finally { Files.deleteIfExists(temporary); }
        } catch (IOException failure) { throw new IllegalStateException("REPORT-PRESENTATION: cannot publish the owned geometry profile", failure); }
    }
    static void inspect(Path report) {
        try {
            String html = Files.readString(report);
            var match = Pattern.compile(Pattern.quote(MARKER) + " data-atf-original-sha256=\"([0-9a-f]{64})\">(.*?)</style>", Pattern.DOTALL).matcher(html);
            if (html.indexOf(MARKER) < 0 || html.indexOf(MARKER) != html.lastIndexOf(MARKER) || !match.find() || !match.group(2).equals(profile()))
                throw new IOException("REPORT-PRESENTATION: the candidate must retain exactly the packaged consumer profile");
            String original = html.substring(0, match.start()) + html.substring(match.end());
            if (!digest(original).equals(match.group(1))) throw new IOException("REPORT-PRESENTATION: published HTML changed outside the consumer profile");
        } catch (IOException failure) { throw new IllegalStateException("REPORT-PRESENTATION: restore the packaged CSS; preserve the original evidence and renderer", failure); }
    }
}
