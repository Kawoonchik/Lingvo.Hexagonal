flowchart TB
    subgraph CompositionRoot ["Lingvo.Bootstrap (Composition Root)"]
        Program["Program.cs / DependencyInjection\n(Вибір InMemory vs JsonFile через конфіг)"]
    end

    subgraph DrivingAdapters ["Вхідні адаптери (Driving Adapters)"]
        RestAdapter["Lingvo.Adapters.In.Rest\n(ASP.NET Core Minimal API / Controllers)"]
        CliAdapter["Lingvo.Adapters.In.Cli\n(Консольне меню CLI)"]
    end

    subgraph Core ["Lingvo.Core (Ядро — без залежностей від фреймворків)"]
        subgraph Application ["Application Layer"]
            InPorts["Ports.In\n(ICreateDeckUseCase, IStartStudySessionUseCase, ...)"]
            Services["Services\n(DeckService, StudySessionService, FlashcardService)"]
            OutPorts["Ports.Out\n(IDeckRepositoryPort, IStudySessionRepositoryPort, IUserRepositoryPort)"]
        end
        Domain["Domain Layer\n(User, Deck, Flashcard, ReviewSchedule,\nStudySession, ReviewLog, DomainException)"]
    end

    subgraph DrivenAdapters ["Вихідні адаптери (Driven Adapters)"]
        InMemAdapter["Lingvo.Adapters.Out.InMemory\n(InMemoryDeckRepository, ...)"]
        JsonAdapter["Lingvo.Adapters.Out.JsonFile\n(JsonFileDeckRepository, DataSeeder)"]
    end

    RestAdapter --> InPorts
    CliAdapter --> InPorts

    Services -.->|implements| InPorts
    Services --> Domain
    Services --> OutPorts

    InMemAdapter -.->|implements| OutPorts
    JsonAdapter -.->|implements| OutPorts

    Program --> RestAdapter
    Program --> CliAdapter
    Program --> Services
    Program --> InMemAdapter
    Program --> JsonAdapter