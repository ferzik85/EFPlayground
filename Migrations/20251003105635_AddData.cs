using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFPlayground.Migrations
{
    public partial class AddData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
INSERT INTO Authors (Name) VALUES
 ('Agatha Christie'),
 ('J K Rowling'),
 ('George Orwell'),
 ('Jane Austen'),
 ('Mark Twain'),
 ('Ernest Hemingway'),
 ('Isaac Asimov'),
 ('Stephen King'),
 ('Haruki Murakami'),
 ('Chimamanda Ngozi Adichie');
""");

            migrationBuilder.Sql("""
INSERT INTO Stores (Alias, City) VALUES
 ('The Book Nook','London'),
 ('Readers Haven','New York'),
 ('Page Turners','Paris'),
 ('Novel Ideas','Tokyo'),
 ('Bound to Please','Sydney'),
 ('The Reading Room','Toronto'),
 ('Bookworm Central','Berlin'),
 ('Literary Lane','San Francisco'),
 ('The Storyteller','Dublin'),
 ('Epic Reads','Cape Town');
""");

            migrationBuilder.Sql("""
INSERT INTO Books (Title, Content) VALUES
 ('War and Peace (Book 1)','Mystery tale set around locale 1.'),
 ('Arcane Academy (Book 2)','Magical narrative exploring theme 2.'),
 ('Watchful Shadows (Book 3)','Speculative dystopia experiment 3.'),
 ('Regency Hearts (Book 4)','Romantic period piece chapter 4.'),
 ('River Journeys (Book 5)','Humorous adventure on river 5.'),
 ('Salt and Storm (Book 6)','Minimalist struggle at sea 6.'),
 ('Empire Equations (Book 7)','Futuristic psychohistory arc 7.'),
 ('The Overlook Haunting (Book 8)','Psychological hotel horror 8.'),
 ('Silent Shore Dreams (Book 9)','Surreal parallel worlds nexus 9.'),
 ('Sun of Heritage (Book 10)','Historical resilience portrait 10.'),
 ('Clockwork Secrets (Book 11)','Mystery escalation case 11.'),
 ('Runes of the Hall (Book 12)','Arcane academy discovery 12.'),
 ('Glass Screens (Book 13)','Totalitarian surveillance angle 13.'),
 ('Gilded Manners (Book 14)','Regency social satire 14.'),
 ('Painted Fences (Book 15)','Exploratory satire journey 15.'),
 ('Mariner''s Vigil (Book 16)','Isolation and endurance sketch 16.'),
 ('Foundation Crisis (Book 17)','Galactic empire cycle 17.'),
 ('Echoes in Corridor 237 (Book 18)','Supernatural dread corridor 18.'),
 ('Cafè of Mirrors (Book 19)','Dream layering motif 19.'),
 ('Threads of Legacy (Book 20)','Post-colonial family saga 20.'),
 ('Midnight Cipher (Book 21)','Whodunit pattern 21.'),
 ('Wandwright Trials (Book 22)','Spellcraft tournament arc 22.'),
 ('Redacted Voices (Book 23)','Censorship resistance thread 23.'),
 ('Ballroom Letters (Book 24)','Courtship miscommunication 24.'),
 ('Sawyer''s Return (Book 25)','Adolescent escapade riff 25.'),
 ('Currents of Silence (Book 26)','Mariner endurance echo 26.'),
 ('Robotic Paradox (Book 27)','Robotics logic twist 27.'),
 ('Hotel Threshold (Book 28)','Night terrors crescendo 28.'),
 ('Cafe Without Maps (Book 29)','Metaphysical cafe encounter 29.'),
 ('Ancestral Lines (Book 30)','Identity reconstruction study 30.'),
 ('Country House Cipher (Book 31)','Country manor puzzle 31.'),
 ('Relic of Emberhall (Book 32)','Mystic artifact quest 32.'),
 ('Algorithm State (Book 33)','Ideology fracture lens 33.'),
 ('Turning Seasons (Book 34)','Elegance and irony layer 34.'),
 ('Hannibal Bend (Book 35)','Frontier satire reprise 35.'),
 ('Sea of Stillness (Book 36)','Santiago style endurance 36.'),
 ('Psychohistoric Drift (Book 37)','Foundation crisis pivot 37.'),
 ('Crimson Carpets (Book 38)','Cabin fever spiral 38.'),
 ('Tide of Whispered Names (Book 39)','Subconscious ocean drift 39.'),
 ('House of Return (Book 40)','Heritage reconstruction arc 40.'),
 ('Gallery of Clues (Book 41)','Forensic clue network 41.'),
 ('Codex Vault (Book 42)','Runic library secret 42.'),
 ('Grammar of Control (Book 43)','Language as control 43.'),
 ('Austen Echo (Book 44)','Ballroom repartee volley 44.'),
 ('Riverside Pranks (Book 45)','Mischief downriver shard 45.'),
 ('Vessel of Patience (Book 46)','Quiet endurance vessel 46.'),
 ('Psychohistoric Prelude (Book 47)','Psychohistorian prelude 47.'),
 ('Mirror Suite (Book 48)','Hallway apparition phase 48.'),
 ('Town of Paper Doors (Book 49)','Silent town riddle 49.'),
 ('Inheritance of Light (Book 50)','Diaspora perspective frame 50.'),
 ('Mosaic of Alibis (Book 51)','Labyrinthine alibi mesh 51.'),
 ('Sigil Forge (Book 52)','Elemental duel nexus 52.'),
 ('Erased Syntax (Book 53)','Orthodoxy tension thread 53.'),
 ('Sisters at Court (Book 54)','Sisterhood and station 54.'),
 ('River Satire (Book 55)','Satirical escapade echo 55.'),
 ('Lines Against Current (Book 56)','Sea worn resolve 56.'),
 ('Recursive Chronicle (Book 57)','Chronicle recursion 57.'),
 ('Door of Static (Book 58)','Threshold entity 58.'),
 ('Narrator in Rain (Book 59)','Shifting narrator 59.'),
 ('Hearth of Quiet (Book 60)','Healing narrative 60.'),
 ('Pawned Heirloom (Book 61)','Obscure heirloom 61.'),
 ('Arc Convergence (Book 62)','Arcane conduit 62.'),
 ('Blank Archive (Book 63)','Data erased 63.'),
 ('Etiquette Gambit (Book 64)','Etiquette duel 64.'),
 ('Fence Illusion (Book 65)','Fence painting 65.'),
 ('Current and Gulf (Book 66)','Gulf current 66.'),
 ('Second Meridian (Book 67)','Second empire 67.'),
 ('Twins in Glass (Book 68)','Mirror twins 68.'),
 ('Desert Scriptorium (Book 69)','Sand library 69.'),
 ('Path of Generations (Book 70)','Generational path 70.'),
 ('Cipher Garden (Book 71)','Cipher garden 71.'),
 ('Convergent Runes (Book 72)','Runes converged 72.'),
 ('Semantic Wars (Book 73)','Syntax wars 73.'),
 ('Beneath the Veneer (Book 74)','Beneath veneer 74.'),
 ('Pranks in Sequence (Book 75)','Prank cascade 75.'),
 ('Tidal Vigil (Book 76)','Tide vigil 76.'),
 ('Entropy Ledger (Book 77)','Entropy curve 77.'),
 ('Cadence of Doors (Book 78)','Door cadence 78.'),
 ('Fragmented Rain (Book 79)','Rain fragment 79.'),
 ('Silent Ember (Book 80)','Silent hearth 80.'),
 ('Velvet Parcel (Book 81)','Velvet parcel 81.'),
 ('Spire of the Gryphon (Book 82)','Gryphon spire 82.'),
 ('Binary Heresy (Book 83)','Binary dissent 83.'),
 ('Debut Season (Book 84)','Season debut 84.'),
 ('Ink and Irony (Book 85)','Ink satire 85.'),
 ('Harbor Lanterns (Book 86)','Harbor vigil 86.'),
 ('Star Chronicle (Book 87)','Star ledger 87.'),
 ('Chorus of Static (Book 88)','Static chorus 88.'),
 ('Atlas of Fog (Book 89)','Fog atlas 89.'),
 ('Pattern Loom (Book 90)','Loom pattern 90.'),
 ('Cipher Clock (Book 91)','Clock cipher 91.'),
 ('Glyph Obsidian (Book 92)','Obsidian glyph 92.'),
 ('Silent Quorum (Book 93)','Quorum silence 93.'),
 ('Letters in Green (Book 94)','Garden letter 94.'),
 ('Repairing Folly (Book 95)','Folly repair 95.'),
 ('Echo Harbor (Book 96)','Harbor echo 96.'),
 ('Spiral Logic (Book 97)','Logic spiral 97.'),
 ('Hush of Crimson (Book 98)','Crimson hush 98.'),
 ('Lantern Drifts (Book 99)','Lantern drift 99.'),
 ('Final Cadence (Book 100)','Final cadence close 100.');
""");

            migrationBuilder.Sql("""
INSERT INTO AuthorBook (AuthorsAuthorId, BooksBookId) VALUES
 (1,1),(2,2),(3,3),(4,4),(5,5),(6,6),(7,7),(8,8),(9,9),(10,10),
 (1,11),(2,12),(3,13),(4,14),(5,15),(6,16),(7,17),(8,18),(9,19),(10,20),
 (1,21),(2,22),(3,23),(4,24),(5,25),(6,26),(7,27),(8,28),(9,29),(10,30),
 (1,31),(2,32),(3,33),(4,34),(5,35),(6,36),(7,37),(8,38),(9,39),(10,40),
 (1,41),(2,42),(3,43),(4,44),(5,45),(6,46),(7,47),(8,48),(9,49),(10,50),
 (1,51),(2,52),(3,53),(4,54),(5,55),(6,56),(7,57),(8,58),(9,59),(10,60),
 (1,61),(2,62),(3,63),(4,64),(5,65),(6,66),(7,67),(8,68),(9,69),(10,70),
 (1,71),(2,72),(3,73),(4,74),(5,75),(6,76),(7,77),(8,78),(9,79),(10,80),
 (1,81),(2,82),(3,83),(4,84),(5,85),(6,86),(7,87),(8,88),(9,89),(10,90),
 (1,91),(2,92),(3,93),(4,94),(5,95),(6,96),(7,97),(8,98),(9,99),(10,100);
""");

            migrationBuilder.Sql("""
INSERT INTO BookStore (BooksBookId, StoresStoreId) VALUES
 (1,1),(2,2),(3,3),(4,4),(5,5),(6,6),(7,7),(8,8),(9,9),(10,10),
 (11,1),(12,2),(13,3),(14,4),(15,5),(16,6),(17,7),(18,8),(19,9),(20,10),
 (21,1),(22,2),(23,3),(24,4),(25,5),(26,6),(27,7),(28,8),(29,9),(30,10),
 (31,1),(32,2),(33,3),(34,4),(35,5),(36,6),(37,7),(38,8),(39,9),(40,10),
 (41,1),(42,2),(43,3),(44,4),(45,5),(46,6),(47,7),(48,8),(49,9),(50,10),
 (51,1),(52,2),(53,3),(54,4),(55,5),(56,6),(57,7),(58,8),(59,9),(60,10),
 (61,1),(62,2),(63,3),(64,4),(65,5),(66,6),(67,7),(68,8),(69,9),(70,10),
 (71,1),(72,2),(73,3),(74,4),(75,5),(76,6),(77,7),(78,8),(79,9),(80,10),
 (81,1),(82,2),(83,3),(84,4),(85,5),(86,6),(87,7),(88,8),(89,9),(90,10),
 (91,1),(92,2),(93,3),(94,4),(95,5),(96,6),(97,7),(98,8),(99,9),(100,10);
""");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM AuthorBook WHERE BooksBookId IN (SELECT BookId FROM Books WHERE Title LIKE '%(Book %')");
            migrationBuilder.Sql("DELETE FROM BookStore WHERE BooksBookId IN (SELECT BookId FROM Books WHERE Title LIKE '%(Book %')");
            migrationBuilder.Sql("DELETE FROM Books WHERE Title LIKE '%(Book %'");
            migrationBuilder.Sql("DELETE FROM Authors WHERE Name IN ('Agatha Christie','J K Rowling','George Orwell','Jane Austen','Mark Twain','Ernest Hemingway','Isaac Asimov','Stephen King','Haruki Murakami','Chimamanda Ngozi Adichie')");
            migrationBuilder.Sql("DELETE FROM Stores WHERE Alias IN ('The Book Nook','Readers Haven','Page Turners','Novel Ideas','Bound to Please','The Reading Room','Bookworm Central','Literary Lane','The Storyteller','Epic Reads')");
        }
    }
}