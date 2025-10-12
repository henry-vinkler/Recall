DELETE FROM "Answers" WHERE "Id" IN (101,102,103,104,201,202,203,204,301,302,303,304);
DELETE FROM "Questions" WHERE "Id" IN (1,2,3);
DELETE FROM "Questionnaires" WHERE "Id" = 1;

INSERT INTO "Questionnaires" ("Id", "Title")
VALUES (1, 'Küsimustik');

INSERT INTO "Questions" ("Id", "Text", "QuestionnaireId") VALUES
(1, 'Küsimuse tekst 1', 1),
(2, 'Küsimuse tekst 2', 1),
(3, 'Küsimuse tekst 3', 1);

INSERT INTO "Answers" ("Id", "Text", "IsCorrect", "QuestionId") VALUES
(101, 'Vastuse tekst 1', FALSE, 1),
(102, 'Vastuse tekst 2', TRUE , 1),
(103, 'Vastuse tekst 3', FALSE, 1),
(104, 'Vastuse tekst 4', FALSE, 1),

(201, 'Õige vastus',     TRUE , 2),
(202, 'Vastuse tekst',   FALSE, 2),
(203, 'Vastuse tekst',   FALSE, 2),
(204, 'Vastuse tekst',   FALSE, 2),

(301, 'Vastuse tekst',   FALSE, 3),
(302, 'Vastuse tekst',   FALSE, 3),
(303, 'Õige vastus',     TRUE , 3),
(304, 'Vastuse tekst',   FALSE, 3);

SELECT "Id","Title" FROM "Questionnaires";
SELECT "Id","Text","QuestionnaireId" FROM "Questions" ORDER BY "Id";
SELECT "Id","Text","IsCorrect","QuestionId" FROM "Answers" ORDER BY "Id";
