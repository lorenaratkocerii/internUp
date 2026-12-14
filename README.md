# internUp
InternUp eshte nje platforme online qe lidh studentet me kompanite dhe institucionet qe ofrojne mundesi per praktika profesionale. Platforma u mundeson studenteve te kerkojne, te gjejne dhe te aplikojne per praktika, te zhvillojne aftesite e tyre profesionale dhe te fitojne pervojen e pare ne tregun e punes.

## Tabela e pergjegjesive

| Anetari | Moduli | Paketat / Klasat |
|---|---|---|
| Olsa | FAQ, Fushat (Career Fields), Kontakti + mesazhet ne panelin e adminit | **Controllers:** `FaqController`, `AdminFaqController`, `CareerFieldsController`, `AdminCareerFieldsController`, `ContactController`, `AdminContactController`<br>**Application:** `FaqService`, `FaqDtos`, `CareerFieldService`, `CareerFieldDtos`, `ContactService`, `ContactDtos`, `IFaqUseCases`, `ICareerFieldUseCases`, `IContactUseCases`, `IFaqRepository`, `ICareerFieldRepository`, `IContactMessageRepository`<br>**Domain:** `FaqItem`, `CareerField`, `ContactMessage`<br>**Infrastructure:** `EfFaqRepository`, `EfCareerFieldRepository`, `EfContactMessageRepository`, `FaqItemConfiguration`, `CareerFieldConfiguration`, `ContactMessageConfiguration`, `FaqSeeder`, `CareerFieldSeeder`<br>**Frontend:** `features/faq`, `features/career-paths`, `features/contact`, `domain/career`, `faqUseCases.js`, `careerPathUseCases.js`, `contactUseCases.js`, `HttpFaqRepository`, `HttpCareerFieldRepository`, `HttpContactRepository` |
