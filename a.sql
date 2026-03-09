drop schema bucketlistDB;
create schema if not exists BucketListDB;
use BucketListDB;
create table if not exists BucketListDB.User(
	idUser int auto_increment not null,
    nameUser varchar(60) not null unique,
    passWordUser varchar(60) not null,
    primary key (idUser) );
insert into BucketListDB.User
(nameUser, passWordUser) values
('Lea', '1234');
 create table if not exists BucketListDB.BucketListItem(
	idBucketListItem int auto_increment not null,
    nameBucketListItem varchar(60) not null unique,
    descriptionBucketListItem varchar(600) not null,
    primary key (idBucketListItem) );
insert into BucketListDB.BucketListItem
(nameBucketListItem,descriptionBucketListItem) values
('Op rave draaien', 'Scary_Tomato op soundcloud'),
('Nürburgring met motor','Vrooom!!'),
('Thunderdome', 'Hakke!'),
('Split the G in de Guinness brouwerij','Gonster?');

create table if not exists BucketListDB.PersonalBucketList(
	fkUser int not null,
    fkBucketListItem int not null,
    executed bool default '0',
    primary key (fkUser, fkBucketListItem),
    foreign key (fkUser) references BucketListDB.User(idUser),
    foreign key (fkBucketListItem) references BucketListDB.BucketListItem(idBucketListItem));
insert into BucketListDB.PersonalBucketList
(fkUser, fkBucketListItem) values
(1,1);
