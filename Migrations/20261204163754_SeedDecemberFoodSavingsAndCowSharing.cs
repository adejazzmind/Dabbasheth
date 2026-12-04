using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dabbasheth.Migrations
{
    /// <inheritdoc />
    public partial class SeedDecemberFoodSavingsAndCowSharing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO thriftgroups (groupname, status, categoryamount, monthlycontribution, durationmonths, frequency, totalmembers, createdat, startdate)
VALUES ('December Food Savings 2026', 'Active', 0, 0, 9, 'Monthly', 10, now(), '2026-03-01');

INSERT INTO thriftplans (useremail, title, targetamount, currentsavings, frequency, startdate, maturitydate, status, thriftgroupid, payoutorder, hascollected, slots)
VALUES
('tolulope.samson@manual.iesurbanhub','December Food Savings - Tolulope Samson',0,90000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('adeolu.mayowa@manual.iesurbanhub','December Food Savings - Adeolu Mayowa',0,90000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('mercy.jack@manual.iesurbanhub','December Food Savings - Mercy Jack',0,180000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('aderonke.johnson@manual.iesurbanhub','December Food Savings - Aderonke Johnson',0,25000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('toluwanimi.adebayo@manual.iesurbanhub','December Food Savings - Toluwanimi Adebayo',0,45000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('tolani.ajibola@manual.iesurbanhub','December Food Savings - Tolani Ajibola',0,70000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('ezebuiro.victor@manual.iesurbanhub','December Food Savings - Ezebuiro Victor',0,80000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('adefunke.ogunbore@manual.iesurbanhub','December Food Savings - Adefunke Ogunbore',0,160000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('temitope.fashola@manual.iesurbanhub','December Food Savings - Temitope Fashola',0,40000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1),
('korede.awoyemi@manual.iesurbanhub','December Food Savings - Korede Awoyemi',0,100000,'Monthly','2026-03-01','2026-11-30','Active',(SELECT id FROM thriftgroups WHERE groupname='December Food Savings 2026'),0,false,1);

INSERT INTO contributionrecords (thriftplanid, periodlabel, amountpaid, paiddate, ispaid)
VALUES
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'March 2026',10000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'April 2026',10000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'May 2026',10000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'June 2026',10000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'July 2026',10000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'August 2026',10000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'September 2026',10000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'October 2026',10000,'2026-10-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolulope Samson'),'November 2026',10000,'2026-11-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'March 2026',10000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'April 2026',10000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'May 2026',10000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'June 2026',10000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'July 2026',10000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'August 2026',10000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'September 2026',10000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'October 2026',10000,'2026-10-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adeolu Mayowa'),'November 2026',10000,'2026-11-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'March 2026',20000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'April 2026',20000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'May 2026',20000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'June 2026',20000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'July 2026',20000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'August 2026',20000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'September 2026',20000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'October 2026',20000,'2026-10-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Mercy Jack'),'November 2026',20000,'2026-11-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Aderonke Johnson'),'March 2026',10000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Aderonke Johnson'),'April 2026',5000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Aderonke Johnson'),'May 2026',5000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Aderonke Johnson'),'June 2026',5000,'2026-06-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'March 2026',5000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'April 2026',5000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'May 2026',5000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'June 2026',5000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'July 2026',5000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'August 2026',5000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'September 2026',5000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'October 2026',5000,'2026-10-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Toluwanimi Adebayo'),'November 2026',5000,'2026-11-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'March 2026',10000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'April 2026',10000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'May 2026',10000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'June 2026',10000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'July 2026',10000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'September 2026',10000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Tolani Ajibola'),'October 2026',10000,'2026-10-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'March 2026',10000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'April 2026',10000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'May 2026',10000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'June 2026',10000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'July 2026',10000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'August 2026',10000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'September 2026',10000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Ezebuiro Victor'),'October 2026',10000,'2026-10-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'March 2026',20000,'2026-03-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'April 2026',20000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'May 2026',20000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'June 2026',20000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'July 2026',20000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'August 2026',20000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'September 2026',20000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Adefunke Ogunbore'),'October 2026',20000,'2026-10-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Temitope Fashola'),'April 2026',10000,'2026-04-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Temitope Fashola'),'July 2026',10000,'2026-07-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Temitope Fashola'),'August 2026',10000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Temitope Fashola'),'October 2026',10000,'2026-10-01',true),

((SELECT id FROM thriftplans WHERE title='December Food Savings - Korede Awoyemi'),'May 2026',20000,'2026-05-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Korede Awoyemi'),'June 2026',20000,'2026-06-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Korede Awoyemi'),'August 2026',20000,'2026-08-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Korede Awoyemi'),'September 2026',20000,'2026-09-01',true),
((SELECT id FROM thriftplans WHERE title='December Food Savings - Korede Awoyemi'),'November 2026',20000,'2026-11-01',true);

INSERT INTO thriftgroups (groupname, status, categoryamount, monthlycontribution, durationmonths, frequency, totalmembers, createdat, startdate)
VALUES ('December Cow-Sharing 2026', 'Active', 780000, 30000, 1, 'OneTime', 23, now(), '2026-12-01');

INSERT INTO thriftplans (useremail, title, targetamount, currentsavings, frequency, startdate, maturitydate, status, thriftgroupid, payoutorder, hascollected, slots)
VALUES
('tolulope.samson@manual.iesurbanhub','Cow-Sharing December 2026 - Tolulope Samson',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('adeolu@manual.iesurbanhub','Cow-Sharing December 2026 - Mr. Adeolu',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('adefunke.ogunbore@manual.iesurbanhub','Cow-Sharing December 2026 - Adefunke Ogunbore',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('adetola.ajibola@manual.iesurbanhub','Cow-Sharing December 2026 - Adetola Ajibola',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('irede.ogunbore@manual.iesurbanhub','Cow-Sharing December 2026 - Irede Ogunbore',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('folake.folawewo@manual.iesurbanhub','Cow-Sharing December 2026 - Folake Folawewo',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('modest.alaga@manual.iesurbanhub','Cow-Sharing December 2026 - Modest Alaga',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('desire.fashola@manual.iesurbanhub','Cow-Sharing December 2026 - Desire Fashola',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('jack.mercy@manual.iesurbanhub','Cow-Sharing December 2026 - Jack Mercy',60000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,2),
('paul.adedeji@manual.iesurbanhub','Cow-Sharing December 2026 - Paul Adedeji',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('funmilayo.gbadamosi@manual.iesurbanhub','Cow-Sharing December 2026 - Funmilayo Gbadamosi',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('mrs.sanni.tclc@manual.iesurbanhub','Cow-Sharing December 2026 - Mrs. Sanni TCLC (Joel''s Mum)',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('zainab.rmsys@manual.iesurbanhub','Cow-Sharing December 2026 - Zainab (RMSys)',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('zainab.musa@manual.iesurbanhub','Cow-Sharing December 2026 - Zainab Musa',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('toluwanimi.adebayo@manual.iesurbanhub','Cow-Sharing December 2026 - Toluwanimi Adebayo',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('mr.johnson@manual.iesurbanhub','Cow-Sharing December 2026 - Mr. Johnson',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('mrs.jimoh@manual.iesurbanhub','Cow-Sharing December 2026 - Mrs. Jimoh (Mum Amziat)',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('bisi.odunsi@manual.iesurbanhub','Cow-Sharing December 2026 - Bisi Odunsi',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('mrs.idowu@manual.iesurbanhub','Cow-Sharing December 2026 - Mrs. Idowu (Purple star)',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('kemi.adediran@manual.iesurbanhub','Cow-Sharing December 2026 - Kemi Adediran',90000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,3),
('cornelius.joy@manual.iesurbanhub','Cow-Sharing December 2026 - Cornelius Joy',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('favour.kuyebi@manual.iesurbanhub','Cow-Sharing December 2026 - Favour Kuyebi',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1),
('nelson.iriekpen@manual.iesurbanhub','Cow-Sharing December 2026 - Nelson Iriekpen',30000,0,'OneTime','2026-12-01','2026-12-19','Active',(SELECT id FROM thriftgroups WHERE groupname='December Cow-Sharing 2026'),0,false,1);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM contributionrecords WHERE thriftplanid IN (
    SELECT id FROM thriftplans WHERE thriftgroupid IN (
        SELECT id FROM thriftgroups WHERE groupname IN ('December Food Savings 2026','December Cow-Sharing 2026')
    )
);
DELETE FROM thriftplans WHERE thriftgroupid IN (
    SELECT id FROM thriftgroups WHERE groupname IN ('December Food Savings 2026','December Cow-Sharing 2026')
);
DELETE FROM thriftgroups WHERE groupname IN ('December Food Savings 2026','December Cow-Sharing 2026');
");
        }
    }
}
