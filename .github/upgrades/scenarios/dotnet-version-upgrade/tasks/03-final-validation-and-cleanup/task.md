# 03-final-validation-and-cleanup: Run full validation and document deferred package-management follow-up

Run full-solution validation after the coordinated upgrade pass, including build and tests, and fix any remaining upgrade-related issues discovered by integration-level compilation or test execution. Ensure no upgrade warnings or errors remain in modified projects.

Because package management was intentionally kept per-project during migration, record a deferred recommendation to evaluate Central Package Management post-upgrade once all projects are stable on a single target framework.

**Done when**: Full solution build succeeds, tests pass, upgrade-related warnings/errors are resolved, and deferred CPM recommendation is documented for post-upgrade cleanup.
