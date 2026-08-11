# How to contribute

One of the easiest ways to contribute is to participate in discussions on GitHub issues. You can also contribute by submitting pull requests with code changes.

## Watch us

To stay informed about the latest news and receive updates from Smartstore, just click on the _Watch_ button at the top of this page.

## Reporting a security issue

Please report any _sensitive_, _critical_, or _urgent_ vulnerabilities by using our [contact form](https://github.com/remotecodehub/RemoteStore/Issues/) and open a issue using the [SECURITY](./.github/ISSUE_TEMPLATES/security.yml) issue template.

## Create an issue

If you stumble across an error, have an improvement suggestion or a feature request, feel free to write an issue to let us know what's on your mind.

### How to write an issue

Before you write an issue, please perform a quick search and have a look if your concern has already been mentioned.
If so, you can vote for this issue. The issues are tracked by the project of repo, so follow this convention of issue types:

- **Milestone** are used to aggregate all features and test plans of the current milestone (in sub-issues); These sub-issues can be of two kindk: **Feature** or **TestPlan**.
- **Feature Issue** also not link branches, because these are used to describe an feature by all functionalities in the main deliverable, aggregating the issues of each deliverable of following kinds:
  - **Task** : Each piece of the main deliverable in the **Feature**.  **Bug** and **Test** may be created, and all will be aggregated to a feature issue. All aggregated **Bug**, **Task** or **Test** issues must be placed as a sub-issue of this **Feature**.
  - **Bug** : Any sort of bug found after the **Task** development or release, in common use (by filling the template manuaLly) or derived from a **Test** run issue.
  - **Test** : A Test Case (with execution or not) for a feature. May belong to a **Test Plan Issue** as well
- **TestPlan** Aggregates **Test** issues as test cases for write (development) or execution (run).
  - **Test** issues are test cases for development or run, related to à **Task** or a **Bug** of a feature.
  
## Participate in discussions

Please keep in mind that issues are only meant to inform us about aspects we need to know.
If you have questions or problems and aren't sure where they belong,
please start a discussion [in our repo](https://github.com/remotecodehub/RemoteStore/discussions) rather than open a new issue.
If we consider it to be an issue, we will create an issue or advise you to create one.

## Contribute

If you are a developer who wants to keep up to date with the latest source code, we recommend downloading the current main branch.
When working with Remote Store as a developer, you will benefit substantially by forking the software before creating some of the adaptations you need. This way, we can, for instance, pull your fork if there's a problem with a feature you're implementing, allowing us to help you. Also, when you have developed a feature or perhaps improvements that you want to contribute to Remote Store, you can very easily make a pull request so we can evaluate your code and determine whether it is relevant to the Remote Store core.

### Submitting a pull request

If you don't know what a pull request is read this article: https://help.github.com/articles/using-pull-requests. Make sure the repository can build and all tests pass. Familiarize yourself with the project workflow and our coding conventions.

Your pull request will now go through extensive checks by the subject matter experts on our team.
Update your pull request according to feedback until it is approved by one of the team members. After that, one of our team members may adjust the branch you merge into based on the expected release schedule.
