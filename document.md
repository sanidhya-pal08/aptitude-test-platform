# **Functional Specifications Document** 

### Aptitude Test Practice Platform 

_Backend: ASP.NET Core 10 Web API (Clean Architecture, CQRS/MediatR, EF Core) | Frontend: Blazor WebAssembly_ 

|**Document Status**|Draft v0.5|
|---|---|
|**Prepared For**|Development & QA Teams|
|**Date**|August 20, 2026|



## 1. Document Control 

#### 1.1 Revision History 

|**Version**|**Date**|**Author**|**Description of Change**|
|---|---|---|---|
|0.1|2026-07-31|Project Owner|Initial draft, converted from raw<br>feature notes into a structured<br>functional specification.|
|0.5|2026-08-20|Project Owner|Revised functional model:<br>Admin-created and assigned tests,<br>candidate question-bank<br>browsing, removal of candidate<br>reporting, clarified review<br>workflow, scoring, test limits,<br>multi-tenancy, and data<br>relationships.|



#### 1.2 Approval 

|**Role**|**Name**|**Signature / Sign-off Date**|
|---|---|---|
|Product Owner / Mentor|||
|Lead Developer|||
|QA Lead|||



#### 1.3 Distribution 

This document is intended for the development team implementing the API and Blazor client, and for the QA/testing team responsible for verifying functional correctness against the requirements defined herein. 

## 2. Introduction 

#### 2.1 Purpose 

This Functional Specifications Document (FSD) describes, in detail, the intended behavior of the Aptitude Test Practice Platform — a web application that allows candidates to practice quantitative, logical, verbal, and analytical aptitude questions under a scored, level-based system, and allows administrators to manage the question bank and monitor platform activity. 

The document translates the original feature notes and sketches into unambiguous, testable functional requirements. Each requirement is assigned a unique identifier (e.g., FR-3.2) so that it can be traced from specification → implementation → test case. 

#### 2.2 Scope 

In scope for this specification: 

- Candidate-facing dashboard and homepage; Admin-facing test creation and assignment flow 

- Test-taking, submission, and scoring experience 

- Points and level-progression system 

- Question bank quality assurance and mandatory pre-publication review 

- Admin/moderator question bank and activity management 

- Multi-tenant data isolation, with tenant-scoped users, questions, tests, assignments, and activity 

   - <u>Core data models for Tenant, User, CandidateProfile, Question, Test, and AdminProfile entities</u> 

   - <u>The app should be designed as a multi-tenant application</u> 

   - <u>In future it will have a mobile app too</u> 

Out of scope for this version (candidates for future iterations): 

- Payment / subscription handling 

- ~~S~~ ocial features (leaderboards beyond global rank, friend challenges) 

- ~~Native mobile applications (confirmed as a planned future-phase item, to be scoped in a subsequent release)~~ 

- Multi-language support 

#### 2.3 Intended Audience 

- Backend developers implementing the Web API (Clean Architecture / CQRS / MediatR / EF Core) 

- Frontend developers implementing the Blazor WebAssembly client 

- QA engineers writing test plans and test cases 

- Project mentor / reviewer validating scope 

#### 2.4 Definitions, Acronyms, and Abbreviations 

|**Term**|**Definition**|
|---|---|
|Candidate|An end user of the platform who takes practice aptitude tests.|
|Admin|A privileged user who manages the tenant's question bank, creates and assigns tests,<br>configures defaults, and oversees tenant activity.|
|Test|A single candidate-specific instance of an Admin-created test assignment, containing a<br>fixed set of questions, candidate answers, status, timing, and score.|
|Question Bank|The tenant-scoped repository of questions maintained by Admins. Approved and<br>Active questions are available for candidate browsing and test generation.|
|Global Rank|A candidate's rank relative to all other candidates in the same tenant, based on<br>cumulative points.|
|FR|Functional Requirement identifier used throughout this document.|
|NFR|Non-Functional Requirement identifier used throughout this document.|
|JWT|JSON Web Token, used for authentication and role-based authorization.|
|Tenant|A logically isolated organization or customer boundary within the multi-tenant<br>platform. Tenant-scoped users, questions, tests, assignments, and activity are isolated<br>fromothertenants.|
|Moderator|A restricted privileged user who reviews and validates questions and manages the<br>question-review queue. Moderators do not create or assign tests or perform question-<br>bank deletion/archive operations.|



#### 2.5 References 

   - Original feature notes: "Design of Test App" (source document supplied by project owner) 

3. System Overview 

#### 3.1 Product Perspective 

The platform is a standalone web application with a REST API backend (ASP.NET Core 10, Clean Architecture, CQRS via MediatR, EF Core for persistence) and a Blazor WebAssembly single-page frontend. 

Because the backend is a REST API decoupled from the Blazor client, its endpoints are consumable by any external application, not only the bundled frontend. The API shall therefore be designed for third-party embeddability: all candidate-, admin-, and moderator-facing functionality shall be reachable through documented, versioned REST endpoints (independent of the Blazor UI), so that another application can integrate the platform's test assignment, scoring, question browsing, and question-bank management functions directly. 

#### 3.2 User Roles 

|**Role**|**Description**|**Key Capabilities**|
|---|---|---|
|Candidate|A registered end user practicing for aptitude<br>tests.|Take Admin-assigned tests, browse approved<br>questions in the tenant question bank, view<br>dashboard, and view global rank.|
|Admin|Manages the tenant's question bank, tests,<br>assignments, defaults, and platform activity.|Add/edit/archive/delete questions, bulk<br>upload, review questions, create and assign<br>tests, configure defaults, and view activity.|
|Moderator|Reviews and validates question content<br>within a tenant.|View/manage the Pending Review queue,<br>approve or reject questions with comments,<br>and view relevant review activity; cannot<br>create or assign tests.|



#### 3.3 Assumptions 

- Candidates must register and authenticate (email + password) before accessing the dashboard, browsing the question bank, or taking assigned tests. 

- Each candidate has exactly one account and one running set of statistics. 

- Tests are single-player and untimed unless a time limit is explicitly configured (see FR-4.2). Tests are created and assigned by an Admin; candidates cannot create, configure, modify, or reassign tests. 

- The platform targets a single language (English) for this version. 

#### 3.4 Dependencies 

- EF Core and a relational database (SQL Server, per current project setup) for persistence. 

- JWT-based authentication and role-based authorization (Reader/Writer/Admin-style roles, consistent with the developer's existing NZWalks-pattern implementation). 

- CSV/XLS parsing library for bulk question upload (Admin feature). 

## 4. Functional Requirements 

Each subsection below describes one functional module: its purpose, detailed behavior, business rules, inputs/outputs, edge cases, and acceptance criteria. Requirement IDs follow the pattern FR-<section>.<number> and are referenced by QA when writing test cases. 

#### 4.1 User Dashboard 

The dashboard is the candidate's personal summary view, showing cumulative performance and standing on the platform. 

##### 4.1.1 Description 

Upon login, the candidate can navigate to a Dashboard view that aggregates their historical performance across all tests taken. 

##### 4.1.2 Functional Requirements 

**FR-1.1:** The system shall display the total number of easy questions solved by the candidate, aggregated across all tests. 

**FR-1.2:** The system shall display the total number of medium questions solved by the candidate. 

**FR-1.3:** The system shall display the total number of hard questions solved by the candidate. 

**FR-1.4:** The system shall calculate and display the candidate's average score per test, computed as (sum of percentage scores across all completed tests) / (number of completed tests). 

**FR-1.5:** The system shall display the number of incomplete (started but not submitted) tests for the candidate. 

**FR-1.6:** The system shall display a paginated list of the candidate's previous tests, each row showing at minimum: date taken, topics, score/marks, and elapsed time. 

FR-1.7: The system shall display the candidate's current global rank within their tenant, computed relative to all candidates in that tenant based on cumulative points (see Section 4.5). 

**FR-1.8:** The system shall present the statistics in FR-1.1 through FR-1.4 (question counts by difficulty and average score) as charts/graphs on the dashboard, in addition to their numeric values. 

##### 4.1.3 Business Rules 

- "Solved" counts a question only once it has been submitted as part of a completed test, regardless of whether the answer was correct. 

- The previous-tests list shall default to sorting by most recent first. 

##### 4.1.4 Edge Cases 

- A candidate with zero completed tests shall see all statistics as 0 and an empty, clearly labeled previous-tests list (not an error state). 

- Tests that were started but not completed are shown on the dashboard as Incomplete for the candidate's own record; the dashboard does not offer a way to resume them, since incomplete tests cannot be re-attempted. 

##### 4.1.5 <u>Pagination rule</u> ~~<u>sAcceptance Criteria</u>~~ 

- ~~<u>GA</u>~~ <u>candidate might have taken many tests over time. The dashboard doesn't load all of them at once , it loads 10 at a time (one "page").</u> ~~<u>iven a candidate with 3 completed tests, when the dashboard loads, then the average score</u> equals the arithmetic mean of the 3 tests' percentage scores, rounded to one decimal place.~~ 

- ~~<u>GE</u>~~ <u>xample: if a candidate has 47 completed tests, the dashboard shows the newest 10 first, with buttons to see the next 10, and so on (5 pages total).</u> ~~<u>iven a candidate with more than one page of previous tests, when the dashboard</u> loads, then only the first page (default page size 10) is returned, with pagination controls to fetch subsequent pages.~~ 

- <u>When the app asks the server for a page, the server sends back three things: the 10 tests for that page, the total number of tests (47), and the total number of pages (5).</u> ~~<u>Concretely: the previous-tests endpoint accepts pageNumber</u> and pageSize query parameters (pageSize defaulting to 10, capped at 50), and returns the requested page of test records together with the total record count and total page count so the client can render pagination controls.~~ 

- <u>The app needs those two extra numbers so it knows how many page buttons to show — otherwise it wouldn't know if there's a "page 2" at all.</u> 

- <u>If a candidate has 10 or fewer tests, there's just one page and no pagination buttons show up.</u> 

- <u>By default the app asks for 10 tests per page, but it can ask for more if needed — up to a max of 50 at a time, so no one can request thousands of rows in one go and slow things down.</u> 

#### 4.2 Homepage 

##### 4.2.1 Description 

The homepage is the candidate's primary navigation and discovery surface, distinct from the statistics-focused Dashboard. 

##### 4.2.2 Functional Requirements 

FR-2.1: The system shall display, prominently on the Homepage, any tests that an Admin has created and assigned to the candidate and that are ready to take (see the "Test Creation & Assignment" flow, Section 4.3). Candidates do not create their own tests. 

**FR-2.2:** The system shall display a progress bar for each question type/category, indicating the proportion of that category's question bank the candidate has attempted. 

**FR-2.3:** The system shall display a list of recommended tests, defined as topics in which the candidate has solved the fewest questions relative to the size of that topic's question pool. 

**FR-2.4:** The system shall allow the candidate to browse all question categories and view all questions within a selected category. 

##### 4.2.3 Business Rules 

- Recommended tests (FR-2.3) shall exclude categories with zero available questions. 

- Progress bars (FR-2.2) shall be computed as (unique questions solved in category) / (total questions in category). 

##### 4.2.4 Edge Cases 

- A brand-new candidate with no history shall see recommendations spanning all categories (since all are equally under-attempted). 

##### 4.2.5 Acceptance Criteria 

- Given a candidate has solved 5 of 50 questions in "Number System" and 40 of 50 in "Algebra," when recommendations are generated, then "Number System" ranks above "Algebra." 

#### 4.3 Test Creation & Assignment Flow 

##### 4.3.1 Description 

Candidates do not configure their own tests. Instead, an Admin creates a test configuration and assigns it to one or more candidates. When a test is assigned to multiple candidates, the system shall create a separate Test instance for each candidate so that each candidate's test has its own status, answers, scoring, elapsed time, and question selection. 

##### 4.3.2 Functional Requirements 

FR-3.1: The system shall allow an Admin to select one or more topics to include in a test and assign the resulting test to one or more candidates, from the full category/topic taxonomy (Section 4.6). Each assigned candidate receives a separate Test instance. 

FR-3.2: The system shall allow an Admin to select the total number of questions in the test, constrained to a minimum of 10 and a maximum of 100. 

FR-3.3: The system shall allow an Admin to select the number of easy, medium, and hard questions to include, such that the three values sum to the total selected in FR-3.2. 

FR-3.4: The system shall allow an Admin to configure default values for topics, question count, and difficulty distribution, pre-populated according to a candidate's current level (see Section 4.5.2), so that assigning a test can be a single action when no customization is needed. 

FR-3.5: When a test is created for a candidate, the system shall run a selection algorithm that, for each topic/difficulty combination requested (FR-3.1–FR-3.3), randomly draws matching questions from the Active question pool (per FR-8.1a's review workflow) and persists the resulting set as rows in the TestQuestion child table (TestId, QuestionId, DisplayOrder), fixing the exact questions and their order for that candidate's test instance. 

##### 4.3.3 Business Rules 

- By default, question selection for a newly assigned Test instance shall avoid repeating any question that the candidate has already been given in a prior test, drawing from the topic's remaining unseen questions first; only when the unseen pool is insufficient to satisfy the requested count shall previously seen questions be reused, and the candidate shall not be given the same question twice within the same test. 

- If the Admin does not modify the Admin-defined defaults, the test shall be generated using those defaults unchanged. 

- Question selection within chosen topics/difficulties shall be randomized, without repeating a question already included in the candidate's current test. 

- The system shall not allow the Admin to assign a test if the selected topics collectively contain fewer available questions than the requested count. 

##### 4.3.4 Edge Cases 

- If the Admin configures more hard questions in a topic than exist in the bank, the system shall reject the configuration with a clear validation message rather than silently substituting other difficulties. 

FR-3.6: The system shall validate that the sum of easy, medium, and hard question counts equals the total question count before allowing test creation. 

##### 4.3.5 Acceptance Criteria 

- Given an Admin creates a test with 20 questions (10 easy / 5 medium / 5 hard) across "Percentages" and "Time & Work" for a candidate, when the test is generated, then exactly 20 unique questions matching that distribution are assigned to that candidate. 

- Given an Admin configures a total question count of 5, when the Admin attempts to create the test, then the system rejects the request because 5 is below the minimum of 10 (FR-3.2). 

#### 4.4 Test-Taking Experience 

This module is not described in the original feature notes but is required for the platform to be functional end-to-end. Requirements below represent a reasonable minimum implementation and are flagged for confirmation. 

##### 4.4.1 Functional Requirements 

**FR-4.1:** The system shall present test questions one at a time (or in a paginated/scrollable list — to be confirmed) with the ability to navigate between answered and unanswered questions before submission. 

**FR-4.2:** The system shall track elapsed time from test start to submission and persist it on the Test record. 

**FR-4.3:** The system shall not allow a candidate to save progress and resume a test later; a test that is not submitted in its original session is marked Incomplete and cannot be re-attempted (see edge cases, Section 4.4.2). 

**FR-4.4:** The system shall, upon submission, calculate the raw score, percentage score, and points earned (Section 4.5) and persist them to the Test record. 

**FR-4.5:** The system shall, after submission, display a results summary including per-question correctness and, where available, an explanation for each question. 

##### 4.4.2 Edge Cases 

- A candidate must complete a test in the session in which it was started. If a candidate closes the browser, navigates away, or otherwise stops mid-test without submitting, the system shall mark that test as Incomplete; it is not resumable, and the candidate cannot re-attempt that same test instance. 

- A test with zero questions answered at submission time shall still be accepted and scored as 0. 

#### 4.5 Scoring and Leveling System 

##### 4.5.1 Points 

Each question awards points based on its difficulty when answered correctly: 

|**Difficulty**|**Points Awarded**|
|---|---|
|Easy|4|
|Medium|4|
|Hard|4|



**FR-5.1:** The system shall award points to a candidate only for questions answered correctly, per the point values above. **FR-5.2:** The system shall accumulate points on the candidate's profile across all completed tests. 

FR-5.2a: The system shall support optional negative marking in which an incorrect attempted answer deducts 1 point when negative marking is enabled; unanswered questions shall not incur a deduction. 

FR-5.2b: The system shall allow an Admin to configure, at the time a test is created (Section 4.3), whether negative marking is applied to that test; this setting shall be stored on the Test record and used when scoring that test's submission. 

**FR-5.2c:** When negative marking is enabled for a test, an unanswered question shall not incur a deduction; only an incorrect, attempted answer shall be penalized. 

##### 4.5.2 Levels 

The candidate's level progresses through the following stages, in order: Beginner → Intermediate → Skilled → Advanced → Expert → Master → Grandmaster. 

FR-5.3: The system shall automatically promote a candidate to the next level once their cumulative points meet or exceed the threshold defined for that level. Level thresholds shall be defined before implementation and maintained as an Admin-configurable platform setting. 

FR-5.4: The system shall use the candidate's current level to determine the default test parameters used by the Admin when creating and assigning a test (FR-3.4). 

##### 4.5.3 Global Rank 

FR-5.5: The system shall compute a candidate's global rank within their tenant as their position when all candidates in that tenant are ordered by cumulative points, descending. 

**FR-5.6:** The system shall recompute global rank at least once whenever a candidate's cumulative points change (realtime or on a defined refresh interval — to be confirmed for performance reasons). 

#### 4.6 Test Categories and Question Taxonomy 

The question bank is organized into four top-level categories, each with defined sub-topics. 

##### 4.6.1 Category Structure 

|**Category**|**Sub-Topics**|
|---|---|
|Quantitative Aptitude|Percentages; Profit & Loss; Speed/Distance/Time; Permutations &<br>Combinations; Number System; Geometry; Time & Work; Ratio &<br>Proportion; Simple & Compound Interest; Probability; Algebra; Data<br>Interpretation|
|Logical Reasoning|Puzzles; Family Relations; Coding-Decoding; Directions; Clocks & Calendars;<br>Analogies|
|Verbal Ability|Para Jumbles; Reading Comprehension; Grammar; Vocabulary|
|Analytical Reasoning|Pattern Recognition; Data Sufficiency; Critical Thinking; Statement &<br>Conclusion|



**FR-6.1:** The system shall store each question with exactly one category and one sub-topic from the taxonomy above. 

**FR-6.2:** The system shall allow the taxonomy (categories and sub-topics) to be extended by an Admin without requiring a code change (i.e., stored as data, not hardcoded enums, wherever practical). 

FR-6.5: The system shall enforce tenant isolation for all tenant-scoped data. Candidates, Admins, and Moderators shall access only users, questions, tests, assignments, and activity belonging to their current TenantId. 

**FR-6.3:** The system shall store the text of any question or option that requires a mathematical formula in LaTeX notation, and the client shall render it using a LaTe ~~X/KaTeX~~ renderer rather than plain text. 

**FR-6.4:** The system shall support an optional supporting image per question: the Admin uploads the image when authoring the question, the file is stored in blob/object storage, and the Question record persists only the resulting URL (see Section 5.2), which the client renders alongside the question text. 

#### 4.7 Question Bank Quality Assurance 

##### 4.7.1 Functional Requirements 

FR-7.1: Candidate-facing question reporting is out of scope. Question quality shall instead be ensured through mandatory pre-publication review. The system shall require every new or edited question to pass through a review and validation workflow (see FR-8.1a) before it is made available in the live question bank. 

FR-7.2: The system shall reject candidate-facing access to any question that has not completed the review workflow with an Approved status. Only questions that are Approved and Active shall be available for candidate browsing or test generation. 

#### 4.8 Admin / Moderator Module 

##### 4.8.1 Functional Requirements 

FR-8.1: The system shall allow an Admin to add a new question, specifying category, sub-topic, difficulty, question text, an optional image, answer options, the correct answer, and an optional explanation. A newly added question shall be created with ReviewStatus = Pending Review and Status = Active, but shall not be available for candidate browsing or test generation until approved. 

FR-8.1a: The system shall require every newly added or edited question to be reviewed and validated by an Admin or Moderator before its ReviewStatus can be changed to Approved. Once approved, an Active question becomes available for candidate browsing and test generation; the system shall reject test generation and candidate browsing for questions that are not both Approved and Active. 

FR-8.2: The system shall allow an Admin to remove (soft-delete) or archive an existing question. 

FR-8.3: The system shall allow an Admin to bulk-upload questions via CSV or XLS file, validating each row against the required question schema and reporting any rows that fail validation. 

FR-8.4: The system shall allow an Admin to add or edit an explanation for any existing question. Any edit to a question's content shall return the question to ReviewStatus = Pending Review before it can be used in tests. 

FR-8.5: The system shall allow an Admin or Moderator to view and manage the queue of questions in Pending Review status (from FR-8.1a), including approving a question to Approved or rejecting it back to its author with comments. 

**FR-8.6:** The system shall allow an Admin to view user activity, at minimum: tests taken and points earned, filterable by candidate. 

FR-8.7: The system shall maintain an activity log of Admin and Moderator actions, recording at minimum: questions reviewed, questions approved or rejected, questions added, questions deleted or archived, questions edited, and tests created or assigned, each with a timestamp and the acting user's identity. 

##### 4.8.2 Business Rules 

- A soft-deleted or archived question (FR-8.2) shall no longer be available for candidate browsing or selectable for new tests but shall remain visible in historical test results already taken. 

- Bulk upload (FR-8.3) shall be transactional per row: a failure in one row shall not prevent valid rows from being imported, but shall be reported back to the Admin. 

##### 4.8.3 Acceptance Criteria 

- Given an Admin uploads a CSV with 100 rows where 3 rows have an invalid difficulty value, when the upload completes, then 97 questions are created and the Admin receives a report identifying the 3 failed rows and the reason for each failure. 

## 5. Data Models 

The following entities represent the core persisted data. Field lists are expanded from the original notes into explicit attributes with suggested types, to support EF Core entity/model design. Types are suggestions and may be adjusted by the developer to match final schema conventions. 

#### 5.1 User 

|**Field**|**Type**|**Description**|
|---|---|---|
|Id|Guid<br>(PK~~)~~<br>~~/ int (PK)~~|Unique user identifier (shared across all roles).|
|TenantId|Guid (FK)|Tenant boundary to which the user belongs. TenantId<br>is required for tenant isolation.|
|Role|enum|Candidate | Admin | Moderator. All users share this<br>single table regardless of role; role-specific attributes<br>live in the child tables below (5.1.1, 5.1.2).|
|Email|string|Login identifier; must be unique.|
|PasswordHash|string|Hashed credential; never stored or transmitted in<br>plaintext.|



All users, regardless of role, are stored in a single User table and are associated with a TenantId. The Role field distinguishes Candidate, Admin, and Moderator users. Role-specific attributes do not live on User; they live in separate one-to-one child tables keyed on UserId, populated only for users with the matching role. This avoids maintaining separate Candidate/Admin identity tables while keeping role-specific data cleanly separated and tenant-scoped. 

##### 5.1.1 CandidateProfile (child table) 

|**Field**|**Type**|**Description**|
|---|---|---|
|UserId|Guid (PK, FK)|Also the primary key of this child table; one-to-<br>one with User where Role = Candidate.|
|QuestionStatsByCategory|related child table|Per-category, per-difficulty counts of questions<br>solved.|
|Points|int|Cumulative points earned (Section 4.5.1).|
|Level|enum/string|Current level: Beginner through Grandmaster.|
|TestsGiven|related table (FK:<br>Test.UserId)|History of completed tests.|
|IncompleteTests|related table (FK:<br>Test.UserId,<br>Status=Incomplete)|Tests started but not submitted.|
|Accuracy|decimal|Percentage of attempted questions answered<br>correctly, all-time.|
|GlobalRank|int (computed)|Derived from Points relative to all candidates in<br>the same tenant; not persisted directly, or cached<br>with a refresh strategy.|



##### 5.1.2 AdminProfile (child table) 

|**Field**|**Type**|**Description**|
|---|---|---|
|UserId|Guid (PK, FK)|Also the primary key of this child<br>table; one-to-one with User where Role<br>= Admin/Moderator.|
|ActivityLog|related table (FK:<br>AdminActivityLogEntry.AdminProfileUserId)|History of admin/moderator actions<br>performed by this user (e.g., question<br>review decisions, test assignments).|



5.2 Question 

|**Field**|**Type**|**Description**|
|---|---|---|
|Id|Guid (PK)|Unique question identifier.|
|TenantId|Guid (FK)|Tenant boundary for the question. Candidates and<br>Admins can access only questions belonging to their<br>tenant.|
|Category|string / FK|Top-level category (Section 4.6.1).|
|SubTopic|string / FK|Sub-topic within the category.|
|Difficulty|enum|Easy | Medium | Hard.|
|Image|string (URL, nullable)|Optional supporting image. The file itself is uploaded<br>by the Admin and stored in blob/object storage; only<br>its resulting URL is persisted here (see FR-6.4).|
|Options|related child table|Answer choices presented to the candidate. Modeled<br>as a QuestionOption child table (Id (Guid, PK),<br>QuestionId (FK), OptionText, DisplayOrder), one<br>row per choice, so a question can have any number of<br>options without a fixed-width schema.|
|CorrectAnswer|string / FK to Options|The correct option for scoring.|
|Explanation|string, nullable|Optional explanation shown after submission<br>(FR-8.4).|
|ReviewStatus|enum|PendingReview | Approved | Rejected. Approval<br>gates candidate browsing and test selectability.|
|ReviewedByUserId|Guid (FK), nullable|Admin or Moderator UserId that made the latest<br>review decision.|
|ReviewComments|string, nullable|Comments recorded by the reviewer, especially when<br>rejecting a questionbacktoits author.|
|Status|enum|Lifecycle status: Active | Archived | Deleted. Only<br>Active questions that are also Approved are available<br>to candidates.|



#### <u>5.3 Test</u> 

|**Field**|**Type**|**Description**|
|---|---|---|
|Id|Guid<br>(PK)|Unique test identifier.|
|TenantId|Guid<br>(FK)|Tenant boundary for the test instance. All test data is tenant-scoped.|
|UserId|FK|Candidate UserId (FK). Identifies the candidate who owns this Test instance.|
|CreatedByAdminUse<br>rId|Guid<br>(FK)|Admin UserId of the Admin who created and assigned this Test instance.|
|TopicsIncluded|related<br>table /<br>JSON|Topics selected at creation (FR-3.1).|
|NumberOfQuestions|int|Total questions (FR-3.2), 10–100.|
|QuestionsPerTopic|related<br>table /<br>JSON|Breakdown of question count per topic.|



|**Field**|**Type**|**Description**|
|---|---|---|
|DifficultyDistributio<br>n|related<br>table /<br>JSON|Easy/Medium/Hard counts (FR-3.3).|
|ElapsedTime|TimeSpan<br>/ int<br>(seconds)|Time taken to complete (FR-4.2).|
|PercentageScore|decimal|Score as a percentage of total possible.|
|OverallScore|int|Raw points earned on this test (Section 4.5.1).|
|Status|enum|Incomplete | Completed.|
|AssignedQuestions|related<br>child<br>table|The specific questions selected for this test instance. Modeled as a<br>TestQuestion child table (Id (Guid, PK), TestId (FK), QuestionId (FK),<br>DisplayOrder), populated once at test creation by the selection algorithm<br>(FR-3.5).<br>TopicsIncluded/NumberOfQuestions/QuestionsPerTopic/DifficultyDistribution<br>above describe the selection criteria; AssignedQuestions is the resulting fixed<br>set of questions actually shown to the candidate.|



#### 5.4 Entity Relationship Summary 

A single Admin assignment to multiple candidates creates one separate Test record per candidate. The Admin's configuration is used as the template for each candidate-specific instance, while question selection is performed separately for each candidate to enforce the non-repeat rules. 

User (Role=Candidate) 1—1 CandidateProfile; User (Role=Candidate) 1—* Test (a candidate owns many candidate-specific test instances) 

- Test *—* Question via TestQuestion (a test references many questions through TestQuestion; a question can appear in many tests, subject to non-repeat rules — see FR-3.5) 

- Question *—1 User (Role=Admin/Moderator) for the review decision recorded under the FR-8.1a workflow 

- User (Role=Admin) 1—1 AdminProfile; User (Role=Moderator) 1—1 AdminProfile; AdminProfile 1—* AdminActivityLogEntry 

## 6. Non-Functional Requirements 

_Status: draft — this section is flagged for detailed review in a later pass; the sub-sections below are placeholders to be refined once functional requirements stabilize._ 

#### 6.1 Performance 

- NFR-1.1: Dashboard and homepage API responses should return within 500ms under normal load (single-instance, low concurrent users). 

- NFR-1.2: Test generation (FR-3.x) should complete within 5 seconds for the maximum test size of 100 questions. 

#### 6.2 Security 

- NFR-2.1: All API endpoints except registration and login shall require a valid JWT. 

- NFR-2.2: Admin and Moderator endpoints shall enforce role-based authorization and reject requests from Candidate-role tokens with HTTP 403. 

- NFR-2.3: Passwords shall be stored using a salted hash (e.g., ASP.NET Core Identity's default hasher or equivalent), never in plaintext. 

- NFR-2.4: CorrectAnswer values shall not be included in API responses served to a candidate during an in-progress test. 

#### 6.3 Usability 

- NFR-5.1: All empty states (zero tests, zero questions in a category, etc.) shall present a clear message rather than a blank or error screen. 

## 7. Business Rules Summary 

Consolidated reference of key business rules defined throughout this document. 

|**Rule**|**Value / Description**|**Source**|
|---|---|---|
|Question count per test|Minimum 10, maximum 100|FR-3.2|
|Easy question points|4|Section 4.5.1|
|Medium question points|4|Section 4.5.1|
|Hard question points|4|Section 4.5.1|
|Level progression order|Beginner → Intermediate → Skilled → Advanced<br>→ Expert → Master → Grandmaster|Section 4.5.2|
|Level thresholds|TBD — must be defined before implementation|Section 4.5.2|
|Difficulty sum validation|Easy + Medium + Hard must equal total question<br>count|FR-3.6|
|Soft-deleted questions|Excluded from new tests, retained in historical<br>results|Section 4.8.2|
|Test creation and assignment|Admin creates and assigns tests; each candidate<br>receives a separate Test instance|Section 4.3|
|Candidate question browsing|Candidates may browse all Approved and Active<br>questions in their tenant|FR-2.4, FR-7.2|
|Question reporting|Candidate-facing question reporting is not<br>supported|FR-7.1|



