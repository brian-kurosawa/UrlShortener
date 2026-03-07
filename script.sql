create database url_db;

create table Url (
    Id VARCHAR(7) primary key
    ,OriginalUrl varchar(200)
    ,CreatedAt datetime
    ,ExpiresAt datetime
    ,Clicks int
)