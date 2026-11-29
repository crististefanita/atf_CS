# Atf.Tests

Production contains CatalogPage and ProductPage only. The checks project composes NUnit and the two providers, then runs one existing neutral catalog method. The same selectors and four business expectations are retained from the source framework. No provider branch is allowed in the business body.

```mermaid
flowchart LR
    Catalog["Observe first named product"] --> Detail["Open selected product"] --> Identity["Check route and name"] --> Action["Check purchase-action text"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

The scenario reads the configured public demo. Helpers and component checks belong to their responsible modules.

| Entry | Purpose |
|---|---|
| [Project](Atf.Tests.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |
