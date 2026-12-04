-- Senhas de teste: admin123 / atend123 / vet12345
CREATE DATABASE dbPetCare;
GO
USE dbPetCare;
GO

CREATE TABLE Usuario (
    Codigo    INT IDENTITY(1,1) PRIMARY KEY,
    Nome      VARCHAR(100) NOT NULL,
    Email     VARCHAR(120) NOT NULL UNIQUE,
    SenhaHash VARCHAR(255) NOT NULL
);
GO

CREATE TABLE Tutor (
    Codigo           INT IDENTITY(1,1) PRIMARY KEY,
    Nome             VARCHAR(100) NOT NULL,
    CpfCriptografado VARCHAR(200) NOT NULL,
    Telefone         VARCHAR(20)  NOT NULL,
    Email            VARCHAR(120) NULL,
    Endereco         VARCHAR(200) NULL
);
GO

CREATE TABLE Pet (
    Codigo         INT IDENTITY(1,1) PRIMARY KEY,
    Nome           VARCHAR(60) NOT NULL,
    Especie        VARCHAR(30) NOT NULL,
    Raca           VARCHAR(60) NULL,
    DataNascimento DATE NULL,
    TutorId        INT NOT NULL,
    CONSTRAINT FK_Pet_Tutor FOREIGN KEY (TutorId) REFERENCES Tutor(Codigo)
);
GO

CREATE TABLE Agendamento (
    Codigo        INT IDENTITY(1,1) PRIMARY KEY,
    DataHora      DATETIME NOT NULL,
    Servico       VARCHAR(100) NOT NULL,
    StatusServico VARCHAR(30)  NOT NULL DEFAULT 'Agendada',
    PetId         INT NOT NULL,
    UsuarioId     INT NOT NULL,
    CONSTRAINT CK_Agendamento_Status CHECK (StatusServico IN ('Agendada','Realizada','Cancelada')),
    CONSTRAINT FK_Agendamento_Pet     FOREIGN KEY (PetId)     REFERENCES Pet(Codigo),
    CONSTRAINT FK_Agendamento_Usuario FOREIGN KEY (UsuarioId) REFERENCES Usuario(Codigo)
);
GO

INSERT INTO Usuario (Nome, Email, SenhaHash) VALUES
('Administrador', 'admin@petcare.com', '100000.VmAeSZHbbuVwXRL1/DF3CA==.PvwTzuIWwI3YbwMk/ympM2F6NC+eFu8C0om2alRHbHA='),
('Mariana Costa', 'atendente@petcare.com', '100000.4V9xngg2sWT/6pkFh2+aAg==.NfZzQVPiAKmb2+hMKovSbKLswNwNFUFipzO2bsru0bE='),
('Carlos Lima', 'vet@petcare.com', '100000.2/eb0ntdpsMUCHTDcop9rw==.sJUBf63G6TXCC8iJzbydgyzeWbRAaGJOE1CP/DT2aOc=');
GO

INSERT INTO Tutor (Nome, CpfCriptografado, Telefone, Email, Endereco) VALUES
('Ana Paula Souza', 'Ym5EDsCPFyeNpNWCXm6Tf0hFdHntUg5mKRxohnG5iSW28zCDgCWo', '(79) 99811-2233', 'ana.souza@email.com', 'Rua das Flores, 120 - Atalaia, Aracaju/SE'),
('Bruno Oliveira Santos', 'dT7eGg6505aWd+huUU+XaUi9u0JxeLa8W/KOKJqjt7OZKhxFTrhc', '(79) 99922-4455', 'bruno.santos@email.com', 'Av. Beira Mar, 850 - Coroa do Meio, Aracaju/SE'),
('Carla Mendes Lima', 'GwBHGywAZoA4VWJ5Pm9nhvyeW6EfC+7kDFM5PDV6Sy/+zee1LPcj', '(79) 98833-6677', 'carla.lima@email.com', 'Rua Laranjeiras, 45 - Centro, Aracaju/SE'),
('Diego Ferreira Alves', 'Ngc2/l+IjvamtD7AFIc7J439OM+WMmM0YBgr3pmo0u3w3zHzDmf6', '(79) 99744-8899', 'diego.alves@email.com', 'Rua Pacatuba, 300 - Sao Jose, Aracaju/SE'),
('Elisa Barreto Nunes', 'wmEW8J8fxocuwGdM6Xq8eL4J6jIfXJZ5TwevjpQKA6x2NGX2hYDw', '(79) 99655-1020', 'elisa.nunes@email.com', 'Av. Hermes Fontes, 1500 - Salgado Filho, Aracaju/SE');
GO

INSERT INTO Pet (Nome, Especie, Raca, DataNascimento, TutorId) VALUES
('Thor',   'Cachorro', 'Golden Retriever', '2020-03-15', 1),
('Mel',    'Gato',     'Siamês',           '2021-07-02', 1),
('Luna',   'Cachorro', 'Poodle',           '2019-11-20', 2),
('Pipoca', 'Cachorro', 'SRD',              '2022-01-10', 3),
('Nina',   'Gato',     'Persa',            '2018-05-30', 4),
('Bob',    'Cachorro', 'Bulldog Francês',  '2023-02-14', 5);
GO

INSERT INTO Agendamento (DataHora, Servico, StatusServico, PetId, UsuarioId) VALUES
('20261205 09:00:00', 'Consulta de rotina',      'Agendada',  1, 2),
('20261204 14:30:00', 'Banho e tosa',            'Agendada',  3, 2),
('20261210 10:15:00', 'Vacinação',               'Agendada',  2, 3),
('20261202 16:00:00', 'Exame de sangue',         'Realizada', 4, 3),
('20261207 11:00:00', 'Limpeza dentária',        'Agendada',  5, 1),
('20261212 08:30:00', 'Consulta dermatológica',  'Agendada',  6, 2);
GO