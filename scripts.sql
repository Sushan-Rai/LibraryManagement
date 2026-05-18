-- other scripts are available in migrations folder.
select * from "FinePayments";

select * from "BookCopies";

-- to check for fine calculations from the code we insert these scripts
INSERT INTO "Borrowings" ("MemberId", "CopyId", "BorrowDate", "DueDate", "IsFinePaid", "FineAmount")
VALUES (
    1, 
    1, 
    CURRENT_TIMESTAMP - INTERVAL '74 days', 
    CURRENT_TIMESTAMP - INTERVAL '60 days', 
    false, 
    0.00 
);

INSERT INTO "Borrowings" ("MemberId", "CopyId", "BorrowDate", "DueDate", "IsFinePaid", "FineAmount")
VALUES (
    2, 
    1, 
    CURRENT_TIMESTAMP - INTERVAL '20 days', 
    CURRENT_TIMESTAMP - INTERVAL '5 days', 
    false, 
    0.00 
);

INSERT INTO "Borrowings" ("MemberId", "CopyId", "BorrowDate", "DueDate", "IsFinePaid", "FineAmount")
VALUES (
    2, 
    3, 
    CURRENT_TIMESTAMP - INTERVAL '20 days', 
    CURRENT_TIMESTAMP - INTERVAL '5 days', 
    false, 
    0.00 
);

SELECT calculate_member_total_fine(2)

select * from "FinePayments";
