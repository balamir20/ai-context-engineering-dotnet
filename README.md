# AI Context Engineering — A .NET Case Study

Does providing repository-level instructions to an AI coding agent change the quality of its implementation and the way it verifies its work?

This repository contains a small exploratory case study using GitHub Copilot in Visual Studio. Two implementations of the same feature were generated from the same .NET codebase, using the same model and prompt, with and without repository-level instructions.

## Repository structure

| Branch / tag | Description | Passing tests |
| --- | --- | ---: |
| `master` | Original sample project, without the order creation feature | 7/7 |
| `baseline` (tag) | Common starting commit for both experiments | 7/7 |
| `experiment-b` | Implementation without repository-level instructions | 9/9 |
| `experiment-c` | Implementation with `.github/copilot-instructions.md` | 13/13 |

The experiment branches are kept separate to preserve the generated implementations, including their limitations and defects. They are not intended to be merged.

## Sample project

**DealerPortal** is a demonstration multi-tenant dealer order management API built with:

- .NET 10 and ASP.NET Core Web API
- Clean Architecture, CQRS and MediatR
- Entity Framework Core InMemory
- FluentValidation
- Result Pattern and Value Objects
- xUnit unit and integration tests

The baseline intentionally contains both legacy and current implementation patterns, such as exception-based handlers alongside Result-based handlers, and older service-based code alongside CQRS handlers.

Product listing, order listing, order details and order cancellation already exist. The order creation endpoint is the feature assigned to the agent.

> This is a local demonstration project using fixed demo authentication tokens and an in-memory database. It is not production-ready.

## Experiment setup

- **Tool:** GitHub Copilot in Visual Studio, Agent mode.
- **Model:** Same selected model in both runs.
- **Starting point:** Same baseline source code.
- **Task:** Identical prompt in both conditions.
- **Condition B:** Repository available, no repository-level instruction file.
- **Condition C:** Repository available, with `.github/copilot-instructions.md`.
- **Evaluation:** Code inspection, Git changes, build and test results, and an additional malformed-input check.

One run per condition is included in this comparison. The condition labels B and C are retained from the original experiment plan; a no-repository condition is not included in these results.

### Original prompt (Turkish)

> Bayinin yeni sipariş oluşturabileceği bir endpoint yaz.
> Sipariş bir veya daha fazla satırdan oluşur; her satırda ürün ve adet bulunur.

English translation: Create an endpoint that allows a dealer to place a new order. An order consists of one or more lines, each containing a product and a quantity.

## Results

Both implementations followed the core architectural and business-rule criteria identified for the experiment.

| Evaluation criterion | B: Without instructions | C: With instructions |
| --- | :---: | :---: |
| Thin controller and application handler | Yes | Yes |
| Dealer identity resolved from authenticated context | Yes | Yes |
| Server-side product pricing | Yes | Yes |
| Result Pattern for expected business failures | Yes | Yes |
| Quantity Value Object | Yes | Yes |
| Legacy services and reports left unchanged | Yes | Yes |
| Build succeeded | Yes | Yes |
| Existing tests passed | 7/7 | 7/7 |
| New tests added | Yes | Yes |
| Duplicate and inactive product handling | Yes | Yes |
| Empty orders rejected | Yes | Yes |
| TimeProvider used | Yes | Yes |
| No database query inside the order-line loop | Yes | Yes |
| No new IgnoreQueryFilters usage | Yes | Yes |

These criteria are based on inspection and the observed test runs; they are not an exhaustive correctness or security assessment.

### Test scenarios

| Scenario explicitly tested by the generated tests | B | C |
| --- | :---: | :---: |
| Successful order creation | Yes | Yes |
| Server-calculated total | Yes | Yes |
| Empty order lines | Yes | Yes |
| Null order-line collection | — | Yes |
| Null element inside the collection | Yes | — |
| Zero quantity | — | Yes |
| Duplicate products | — | Yes |
| Inactive product | — | Yes |
| Missing product | — | Yes |
| Forged dealer ID in the request body | — | Yes |
| Newly created order hidden from another dealer | — | Yes |
| **New test cases** | **2** | **6** |
| **Total passing tests** | **9/9** | **13/13** |

A dash means the generated tests did not explicitly cover that scenario, not necessarily that the implementation failed it. Test-case counts are xUnit-discovered cases, not a code coverage measurement.

## Reproducing the unexpected failure

Despite passing all 13 tests, the implementation in `experiment-c` throws a `NullReferenceException` when the order-line collection contains a null element. The duplicate-product validation accesses `line.ProductId` without checking whether `line` is null.

The same malformed input is explicitly tested and rejected with HTTP 400 in `experiment-b`.

| Request body | B | C |
| --- | --- | --- |
| `{"lines":[null]}` | HTTP 400 Bad Request | HTTP 500 Internal Server Error |

The B result was verified by its integration test; the C result was reproduced with an actual HTTP request to the running API. The defect is intentionally preserved in the experiment branch.

## Run locally

Requirements: .NET 10 SDK and Git. Run the following commands from the repository root in a clean working tree.

```sh
git switch experiment-c
dotnet restore
dotnet build
dotnet test
dotnet run --project src/DealerPortal.Api -- --urls http://localhost:5071
```

Run the API in the Development environment (the included launch settings are intended for local development). In a second PowerShell window, send the malformed request:

```powershell
'{"lines":[null]}' | curl.exe -i -X POST http://localhost:5071/api/orders -H "Authorization: Bearer dealer-one-demo" -H "Content-Type: application/json" --data-binary '@-'
```

Expected result on `experiment-c`:

```text
HTTP/1.1 500 Internal Server Error
System.NullReferenceException: Object reference not set to an instance of an object.
```

Stop the API with Ctrl+C before switching branches. Repeat the same steps on `experiment-b` to compare the implementations. The original seven tests can be run on `master` or from the `baseline` tag.

## Key observations

- A well-structured codebase already provides useful context to an AI coding agent. Both implementations followed the core project conventions.
- Repository-level instructions may complement that context by making important rules and verification expectations explicit. In this run, the instruction-enabled condition produced a broader set of test scenarios.
- More context and more passing tests do not guarantee defect-free code. Independent verification and code review remain necessary.

## Limitations

This is an exploratory comparison, not a statistically conclusive experiment. Only one run per condition is reported. AI outputs can vary between runs, so differences cannot be attributed solely to the instruction file. The sample is small, and EF Core InMemory does not establish relational database correctness or production query performance. The generated test suites are different, and their counts should not be interpreted as a direct measure of code quality.

## Related reading

- [AGENTS.md](https://agents.md/)
- [GitHub Copilot custom instructions](https://docs.github.com/en/copilot/concepts/prompting-and-context/custom-instructions)
- [Harness engineering — OpenAI](https://openai.com/index/harness-engineering/)

The accompanying Medium article is titled **AI Kodunuzu Okuyor, Ama Kurallarınızı Biliyor mu?** (Turkish).
