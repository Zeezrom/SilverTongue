using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static reading passage content from The Vault of Kings books.
/// Passages are authentic Premortal text extracted from published novels.
/// </summary>
public static class PassageData
{
    private static readonly List<ReadingPassage> _passages = new()
    {
        // BOOK 4: Ahri's Song
        new ReadingPassage
        {
            Id = 1,
            Title = "Ahri's Song",
            PremortalText = @"e' nii nuu've
yi e' nii naa'ywe
e' wvae
mii ii'ee

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

e' nae raast
mii nae e' wvae
mii wil e' wvae
wvae mii ii'ee

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

mii taebae e' naa't
mii taebae e' hu'aak
khen mii ten naa't
mii khen wok e' raast hu'aak

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

mii wil lue
e ert elem
mii wil lue
e ert mae

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae

mii ii'ee
mii ii'ee
e' nii naa'ywe
e' wvae",
            EnglishTranslation = @"The Great Tree
That belongs to the Goddess of Nature
you
I ask to listen to me

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

the good song
my song to you
my desire to you
is that you hear me

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

Give to me wisdom
give to me a tool
that gives me the knowledge
allow me to make a good tool

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

my need is true
the magic lands
i want to be in
the chosen land

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)

hear me
hear me
The Goddess of Nature
to you (meaning to you I ask to hear me)",
            Difficulty = PassageDifficulty.Advanced,
            BookNumber = 4,
            ChapterNumber = null,
            Context = "Traditional Premortal prayer-song sung by Ahri to the Goddess of Nature. This is the most well-known piece of Premortal music in The Vault of Kings series. The song is a reverent plea to be heard, granted wisdom and tools, and allowed entry to the sacred magical lands.",
            Type = PassageType.Song,
            Notes = "This devotional song features a repeated refrain ('hear me / The Goddess of Nature / to you') that emphasizes the supplicant's desire to be heard. The Great Tree (nii nuu've) represents the Goddess of Nature. The song progresses from invocation, to offering one's song as a gift, to requesting wisdom and tools, and finally asking for acceptance into the chosen magical lands. Words like 'nae', 'yi', 'khen', 'mae' are poetic or archaic forms. The structure mirrors traditional prayer forms with repetitive refrains creating a meditative, ritualistic quality.",
            KeyVocabularyIds = new List<int> { 1, 3, 19, 21, 35, 45, 52, 54, 66, 77 } // Mii, Wvae, Naa'ywe, Nuu've, Naa't, Hu'aak, Wil, Taebae, Ert, Elem
        },

        // BOOK 5: Phrases and Incantations

        new ReadingPassage
        {
            Id = 2,
            Title = "The Silver Sun",
            PremortalText = "nii silae e' selest kek'ek",
            EnglishTranslation = "great sphere of heavenly fire",
            Difficulty = PassageDifficulty.Beginner,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "Ancient name for a mystical artifact - a small silver orb that serves as a powerful navigation tool. Found and wielded by Ennadria, the Phoenix (also known as the King of Fire), who uses it to guide the main characters on their journey to the Vault of Kings.",
            Type = PassageType.Phrase,
            Notes = "This phrase names one of the most important artifacts in The Vault of Kings series. While literally meaning 'great sphere of heavenly fire', the 'silver' aspect comes from the orb's physical appearance. The name combines celestial imagery (selest - heavenly/stars) with elemental fire (kek'ek), reflecting both its appearance and its connection to Ennadria, the Phoenix. The artifact's mystical properties make it essential for navigation to sacred places.",
            KeyVocabularyIds = new List<int> { 22, 91, 25, 32 } // Nii, Silae, Selest, Kek'ek
        },

        new ReadingPassage
        {
            Id = 3,
            Title = "Fire Imbument Ritual (The Way of Empowerment)",
            PremortalText = "Los selest, en elem e' kek'ek. Mii wil wvae taebae mii rosu e' maa'taa innaar e' kek'ek rue",
            EnglishTranslation = "Gods and element of Fire. My desire to you is to give my rod of killing (sword) the power of fire to control",
            Difficulty = PassageDifficulty.Intermediate,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "A powerful Fire imbument technique taught by Zee, a Fire master, to Sylas, Samara, and Aamiron. This ritual is part of 'The Way of Empowerment' - one of three distinct styles of Fire Magick (the others being The Way of Sand and The Way of Body). This ritual allows the wielder to bind the element and power of Fire directly to a blade, transforming an ordinary weapon into a fire-infused tool of great power.",
            Type = PassageType.Incantation,
            Notes = "This ritual represents The Way of Empowerment, a philosophy of Fire Magick that focuses on imbuing objects with elemental power. Zee teaches this technique as part of a broader magical tradition. The ritual invokes 'Los selest' (heavenly people/gods) - the full phrase where 'Los' means people/persons and 'selest' means heavenly/of the stars, together referring to divine or godly beings. The element of Fire is then specifically invoked. The phrase 'rosu e' maa'taa' literally means 'rod of killing' - a poetic Premortal term for a sword or blade. The caster asks these divine forces to grant their weapon the 'innaar e' kek'ek rue' (power of fire to control). The 'rue' (control/mind/leadership) at the end emphasizes mastery over the fire element being bound to the weapon. This is practical combat magic rather than purely spiritual invocation, exemplifying how The Way of Empowerment differs from the other two Fire Magick traditions.",
            KeyVocabularyIds = new List<int> { 19, 25, 77, 32, 1, 52, 3, 54, 75, 120, 33, 34 } // Los, Selest, Elem, Kek'ek, Mii, Wil, Wvae, Taebae, Rosu, Maa'taa, Innaar, Rue
        },

        new ReadingPassage
        {
            Id = 4,
            Title = "Fire Armor Imbument Ritual (The Way of Empowerment)",
            PremortalText = "Los selest, en elem e' kek'ek. Mii wil wvae taebae mii rob rok innar e' kek'ek rue",
            EnglishTranslation = "Gods and element of Fire. My desire to you is to give my clothing of stone (armor) the power of fire to control",
            Difficulty = PassageDifficulty.Intermediate,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "The armor variant of the Fire imbument technique taught by Zee to Sylas, Samara, and Aamiron as part of The Way of Empowerment. Nearly identical to the weapon imbument ritual, but this version binds the element and power of Fire to armor instead of a blade, granting the wearer enhanced protection and fire-based defensive capabilities.",
            Type = PassageType.Incantation,
            Notes = "This ritual is structurally identical to the weapon imbument (passage 3), demonstrating the versatility of The Way of Empowerment. The key difference is 'rob rok' (clothing of stone) which means armor, versus 'rosu e' maa'taa' (rod of killing/sword). The phrase 'rob rok' literally translates to 'clothing of stone' - the Premortal term for armor or protective garments. Like its weapon counterpart, this ritual invokes 'Los selest' (heavenly people/gods) - where 'Los' means people/persons and 'selest' means heavenly/of the stars, together referring to divine beings - and the element of Fire, asking these divine forces to grant the armor 'innaar e' kek'ek rue' (power of fire to control). The 'rue' emphasizes the wearer's mastery over the fire element infused into their protection. This shows how The Way of Empowerment can be applied to various objects, not just weapons.",
            KeyVocabularyIds = new List<int> { 19, 25, 77, 32, 1, 52, 3, 54, 73, 27, 33, 34 } // Los, Selest, Elem, Kek'ek, Mii, Wil, Wvae, Taebae, Rob, Rok, Innaar, Rue
        },

        new ReadingPassage
        {
            Id = 5,
            Title = "The Ring of Spirit Death Necromancy",
            PremortalText = "Maa Aar'aa Maa'taa, Wvae innaar mii hir e' wok mii wil. Hir e' aar'aa e' Chemosh 'aat e' mun selest simaa e' set vet maa'taa!",
            EnglishTranslation = "Valuable ethereal death (Ring of Spirit Death), Your power I summon to work my will. Summon the spirit of Chemosh, Dark Moon (reflection of celestial moon) into his body of death!",
            Difficulty = PassageDifficulty.Advanced,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "Maelos, the self-proclaimed King of Darkness and main villain, uses the ancient Ring of Spirit Death artifact to perform powerful necromancy. This ritual commands the spirit of Chemosh - the original and first King of Darkness - to return to his corpse so Maelos can interrogate him about the location of the Vault of Kings. The ritual invokes the power of the Dark Moon, the source of Darkness Magick.",
            Type = PassageType.Incantation,
            Notes = "This is one of the most significant dark magic rituals in the series. 'Maa Aar'aa Maa'taa' (Valuable ethereal death) is the ancient name for the Ring of Spirit Death artifact itself - the opening acknowledges and puts value on the object being used. 'Chemosh' is the proper name of the original King of Darkness whose spirit is being summoned. The phrase ''aat e' mun selest simaa' literally means 'Dark Moon' or 'reflection of celestial moon' - referring to one of two moons in the world. The Light Moon and Dark Moon replace each other on yearly cycles, and the Dark Moon is specifically the source of power for Darkness Magick, making its invocation essential for this necromancy. 'Set vet maa'taa' means 'his body of death' (the corpse).",
            KeyVocabularyIds = new List<int> { 117, 31, 120, 3, 33, 1, 49, 51, 52, 25 } // Maa, Aar'aa, Maa'taa, Wvae, Innaar, Mii, Hir, Wok, Wil, Selest
        },

        new ReadingPassage
        {
            Id = 6,
            Title = "The Void Prophet Commands the Creatures",
            PremortalText = @"Naa kill'en.
Mii ten e' lik'ek towo wvae. Naa set Kill'en.
Towo sil tiem'et.
Mii ii'ee. Mii wvae vaar'aa, nii snae.",
            EnglishTranslation = @"Don't kill.
My have/obtain meal bring you (I will bring you a meal). Don't kill them.
Bring/take little time (wait a little while).
Obey me. I love you (me you love), great creature.",
            Difficulty = PassageDifficulty.Intermediate,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "In the realm of Outer Darkness (Mun Naa Selest e' Kesh - 'world not celestial of darkness'), Thren and several survivors of Maelos' attack find themselves transported into this otherworldly realm and are being attacked by an otherworldly creature. Before the creature can strike, The Void Prophet appears and commands the creatures in ancient Premortal to stand down.",
            Type = PassageType.Dialogue,
            Notes = "The Void Prophet is an ancient being who has existed since the time of the Original Kings, making Premortal his first and native language. His way of speaking is archaic and harder to grasp due to his extreme age. This dialogue shows his authority over the creatures of Outer Darkness through a sequence of commands: first ordering them not to kill, then promising to bring them food instead, asking them to wait, and finally asserting his bond with them through obedience and love. 'Nii snae' (literally 'great/above creature/reptile') is his term of endearment for these otherworldly beings. The phrase structure reflects ancient Premortal grammar patterns that differ from modern usage.",
            KeyVocabularyIds = new List<int> { 55, 123, 1, 53, 46, 50, 3, 2, 45, 39, 22, 16, 95, 114 } // Naa, Kill'en, Mii, Ten, Lik'ek, Towo, Wvae, Set, ii'ee, Vaar'aa, Nii, Snae, Sil, Tiem'et
        },

        new ReadingPassage
        {
            Id = 7,
            Title = "Outer Darkness (Mun Naa Selest e' Kesh)",
            PremortalText = "Mun Naa Selest e' Kesh",
            EnglishTranslation = "World not celestial of darkness",
            Difficulty = PassageDifficulty.Beginner,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "The ancient Premortal name for Outer Darkness - an otherworldly realm beyond the normal world. This is the place where Thren and the survivors are transported after Maelos' attack, and where The Void Prophet dwells with his otherworldly creatures.",
            Type = PassageType.Phrase,
            Notes = "This phrase literally translates to 'world not celestial of darkness', meaning a dark world that is not of the heavens or stars - hence 'Outer Darkness'. 'Mun' means world, 'Naa' negates what follows, 'Selest' means celestial/heavenly/of the stars, and 'Kesh' means darkness. Together, it describes a realm of darkness that exists outside or beyond the celestial order. This is a place of exile and otherworldly power, inhabited by ancient beings and creatures that don't belong to the normal world.",
            KeyVocabularyIds = new List<int> { 94, 55, 25, 30 } // Mun, Naa, Selest, Kesh
        },

        new ReadingPassage
        {
            Id = 8,
            Title = "Premortal Greeting Exchange",
            PremortalText = @"Raast tiem'et e' strae'aa.
Raast tiem'et e' strae'aa. Khen e' le'et hir wyr raast.",
            EnglishTranslation = @"Good time of the moon (good morning/evening - time agnostic).
Good time of the moon. May the sun come with good (may your day be good).",
            Difficulty = PassageDifficulty.Beginner,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "Greeting exchange between Thren and Jaandsun, who are both learning Premortal from The Void Prophet. Thren initiates the greeting and Jaandsun responds with an impressive reply that shows his growing mastery of the language. This moment demonstrates their progress in learning the ancient tongue from their otherworldly teacher.",
            Type = PassageType.Dialogue,
            Notes = "'Raast tiem'et e' strae'aa' literally means 'good time of the moon' and serves as a time-agnostic greeting similar to 'good day' or 'hello' - it can be used at any time without specifying morning, afternoon, or evening. The moon reference makes it universal. Jaandsun's response adds 'Khen e' le'et hir wyr raast' (may the sun come with good), which is a polite well-wishing meaning 'may your day be good' or 'may good fortune accompany you'. The greeting references both moon and sun, showing the balance of celestial bodies. 'Wyr' is an archaic term meaning 'with' or 'also'. Thren is notably impressed with Jaandsun's sophisticated reply in the story.",
            KeyVocabularyIds = new List<int> { 36, 114, 24, 21, 49 } // Raast, Tiem'et, Strae'aa, Le'et, Hir
        },

        new ReadingPassage
        {
            Id = 9,
            Title = "Yes, Ruling Teacher (Respectful Address)",
            PremortalText = "Yaa, maa'ywe e' rue.",
            EnglishTranslation = "Yes, ruling teacher (master teacher).",
            Difficulty = PassageDifficulty.Beginner,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "Respectful form of address used by Thren and Jaandsun when speaking to The Void Prophet. This phrase shows great respect and deference to their ancient teacher, acknowledging both his authority and his role as their instructor in the Premortal language.",
            Type = PassageType.Dialogue,
            Notes = "This is a formal, highly respectful way to address a teacher or master. 'Maa'ywe e' rue' literally means 'man of leadership/teaching' but carries the connotation of 'master teacher' or 'ruling teacher'. The combination of 'maa'ywe' (man) with 'rue' (to lead/mind/teach) creates a title of great respect. When Thren and Jaandsun use this phrase with The Void Prophet, it's similar to calling someone 'Master' in martial arts traditions - acknowledging not just their teaching role but their supreme authority and wisdom. The phrase is always prefaced with 'Yaa' (yes) to show affirmation and respect.",
            KeyVocabularyIds = new List<int> { 56, 8, 34 } // Yaa, Maa'ywe, Rue
        },

        new ReadingPassage
        {
            Id = 10,
            Title = "The Not High Seer (The Void Prophet's Introduction)",
            PremortalText = "Nii Vaer e' Naa.",
            EnglishTranslation = "High Seer (that is) Not / The Not High Seer.",
            Difficulty = PassageDifficulty.Beginner,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "The Void Prophet's self-introduction when Thren first meets him and asks who he is. This is a deeply self-deprecating response - The Void Prophet negates his own title because he believes he has failed his divine mission to keep the world from becoming corrupt. He introduces himself with shame, calling himself 'the Not High Seer' rather than claiming his true title.",
            Type = PassageType.Dialogue,
            Notes = "'Nii Vaer' means 'High Seer' or 'Great Seer' - a title of spiritual authority and prophetic vision. By adding 'e' Naa' (that is Not/negated), he is literally negating his own title, turning 'High Seer' into 'Not High Seer'. This is an act of profound shame and self-condemnation. The Void Prophet feels he has failed in his sacred duty to prevent the world's corruption, and therefore he considers himself unworthy of his title. Rather than proudly claiming 'I am the High Seer', he introduces himself as 'I am the Not High Seer' - essentially saying 'I am not what I was supposed to be'. This grammatical construction of negating one's own title is a powerful expression of failure and unworthiness in Premortal.",
            KeyVocabularyIds = new List<int> { 22, 47, 55 } // Nii, Vaer, Naa
        },

        new ReadingPassage
        {
            Id = 11,
            Title = "Void Magick Imbument Ritual",
            PremortalText = "Hir e' Le'et, hir e' Kesh.",
            EnglishTranslation = "I command Light, I command Darkness.",
            Difficulty = PassageDifficulty.Intermediate,
            BookNumber = 5,
            ChapterNumber = null,
            Context = "Ancient imbument ritual used by Thren to imbue his blade with Void Magick - a rare and powerful form of magic created by combining Light and Darkness elements. This technique is even more ancient than the Way of Empowerment taught by Zee. When performed successfully, the blade glows with the distinctive pink energy of Void.",
            Type = PassageType.Incantation,
            Notes = "This is an extremely ancient form of weapon imbument that predates the Fire Magick techniques. 'Hir' in this ritual context means 'I command' rather than simply 'come' - showing the caster's direct authority over the elements. Void Magick is created by the combination of Light and Darkness, two opposing elemental forces. By commanding both simultaneously, Thren creates the pink-hued Void energy and binds it to his weapon. This ritual structure is simpler than the later Fire imbument rituals, reflecting its more ancient origins. The balance of commanding both Light and Darkness equally is essential - Void Magick requires perfect equilibrium between the two opposing forces. The pink color of Void energy represents the fusion of light and shadow.",
            KeyVocabularyIds = new List<int> { 49, 21, 30 } // Hir, Le'et, Kesh
        },

        // BOOK 6: Passages

        new ReadingPassage
        {
            Id = 12,
            Title = "Commanding the Silver Sun to Find the Vault",
            PremortalText = "Vaer, e' yuvwae e' rey los e' rue",
            EnglishTranslation = "See, the container of important people that lead.",
            Difficulty = PassageDifficulty.Intermediate,
            BookNumber = 6,
            ChapterNumber = null,
            Context = "Ennadria, the Phoenix (King of Fire), speaks this phrase while looking into the Silver Sun - the ancient mystical silver orb artifact. She is attempting to command the artifact to show her the location of the Vault of Kings, but struggles to construct a proper Premortal sentence. This is her imperfect attempt to say 'show me the Vault of Kings'.",
            Type = PassageType.Incantation,
            Notes = "This phrase demonstrates the difficulty of speaking Premortal for those who are not native speakers. Ennadria is trying to command the Silver Sun artifact, but her Premortal grammar and vocabulary are limited. 'Vaer' (see/look) is her command to the artifact. 'Yuvwae e' rey los e' rue' (container of important people that lead) is her creative attempt to describe 'the Vault of Kings' - she's cobbling together words to mean 'the place (container) where the important/great people (rey los) who lead/rule (rue) are'. While grammatically awkward, her intent is clear: she wants the Silver Sun to show her where the Vault of Kings is located. This struggle highlights how difficult it is to use ancient Premortal, especially for ceremonial or magical purposes, without proper training.",
            KeyVocabularyIds = new List<int> { 47, 74, 96, 19, 34 } // Vaer, Yuvwae, Rey, Los, Rue
        },

        new ReadingPassage
        {
            Id = 13,
            Title = "Ancient Doctrine Against the Corruption of Outer Darkness",
            PremortalText = "E' mune aar'aa iin e' Mun Naa Selest e' Kesh ten innaar maal. E' innaar wok vwr e' wil yi aar'aa rasst e' maal. E' het'kaa mune tiem'et ten innaar 'aat wil en ha'et maal. Naa wil maal. Tik e' innaar.",
            EnglishTranslation = @"The many souls of Outer Darkness possess evil power. The power to change the desires of good souls to evil. The ancient doctrine, gains power from evil desires and feelings. Un-desire the evil. Stop the power.",
            Difficulty = PassageDifficulty.Advanced,
            BookNumber = 6,
            ChapterNumber = null,
            Context = "An ancient passage from a sacred tome that Thren and Jaandsun are reading in a temple. The Void Prophet specifically instructed them to study this section in preparation for an extremely dangerous mission they are about to undertake. As they read together, they discuss and debate what the passage means and how it might help them survive what's coming.",
            Type = PassageType.Prose,
            Notes = "This is one of the most important doctrinal passages in the series. It warns that the numerous souls trapped in Outer Darkness possess great evil power - specifically the ability to corrupt good souls by changing their desires from good to evil. The text explains that this ancient doctrine or spiritual truth gains its power from evil desires, thoughts, and feelings. The final commands are clear instructions for protection: 'Naa wil maal' (un-desire the evil / do not desire evil) and 'Tik e' innaar' (stop the power / end their power). The passage contains archaic terms like 'iin' (of/from), 'yi' (of/to), and 'aat' (from), reflecting its ancient origins. This teaching is central to understanding how to resist the corrupting influence of Outer Darkness - by rejecting evil desires, one can stop the evil power from taking hold. The Void Prophet considers this knowledge essential for Thren and Jaandsun's survival.",
            KeyVocabularyIds = new List<int> { 105, 31, 94, 55, 25, 30, 53, 33, 37, 51, 100, 52, 82, 114, 57, 35 } // Mune, Aar'aa, Mun, Naa, Selest, Kesh, Ten, Innaar, Maal, Wok, Vwr, Wil, Het'kaa, Tiem'et, ha'et, Tik
        },

        new ReadingPassage
        {
            Id = 14,
            Title = "Maelos Commands the Broken Soul of Stormbringer",
            PremortalText = @"Mii ii'ee, aar'aa e' Stormbringer. Wvae aar'aa wil ii'ee mi hir. Mii lue wvae rue!
Towo si vet nevwae, khen wvae taebae nevwae aall. En towo tiem'et aall, mii ii'ee, wvae rue!",
            EnglishTranslation = @"Hear me, soul of Stormbringer. Your soul desires to obey my summons. My existence is your mind (I am in control of your mind now).
Go, this new body is able to give you another life. And walk time universe (for all time/for the rest of eternity), my obey (my orders), is your command.",
            Difficulty = PassageDifficulty.Advanced,
            BookNumber = 6,
            ChapterNumber = null,
            Context = "Maelos has captured and broken the soul of Uthren, also known by his powerful name Stormbringer. After defeating him, Maelos imprisoned his soul within a dark orb of his own creation. Now, with complete control over the broken soul, Maelos commands it to leave the orb and enter the body of a powerful creature from the world of the Void, creating a devastatingly powerful monster under his command.",
            Type = PassageType.Incantation,
            Notes = "This is one of the darkest moments in the series - Maelos exercising absolute control over a broken soul. The first command establishes domination: 'Mii ii'ee' (Hear me/Obey me), followed by 'Wvae aar'aa wil ii'ee mi hir' (Your soul desires to obey my summons) and the chilling 'Mii lue wvae rue' (My existence is your mind) - meaning Maelos has completely taken control of Stormbringer's mind and will. The second command forces the soul into a new vessel: 'Towo si vet nevwae' (Go this body new) - commanding it into the Void creature's body. 'Khen wvae taebae nevwae aall' (is able to you give another life) promises new life in this monstrous form. The final phrase 'En towo tiem'et aall, mii ii'ee, wvae rue' (And walk time universe, my obey, is your command) binds the soul for eternity - 'tiem'et aall' means 'time universe' or 'all of time/eternity', meaning Stormbringer must obey Maelos' orders forever. 'Vet' and 'aall' are archaic terms meaning 'body' and 'life/universe'. 'Stormbringer' is Uthren's powerful English title mixed with Premortal.",
            KeyVocabularyIds = new List<int> { 1, 45, 31, 3, 52, 49, 63, 34, 50, 59, 98, 54, 114 } // Mii, ii'ee, Aar'aa, Wvae, Wil, Hir, Lue, Rue, Towo, Si, Nevwae, Taebae, Tiem'et
        },

        new ReadingPassage
        {
            Id = 15,
            Title = "The Void Prophet's Sacrifice Ritual to Outer Darkness",
            PremortalText = "Mii taebae wvae aar'aa e' maa'taa. Towo maa'taa towo e' Mun Naa Selest e' Kesh! Wvae aar'aa naa towo e' mun selest. Wvae aar'aa naa ten e' le'et. Wvae aar'aa yi e' mii! En e' mii taebae e' kesh!",
            EnglishTranslation = @"I give your spirit death. Take death towards Outer Darkness! Your spirit will not go towards the celestial world. Your spirit will not have the light. Your spirit belongs to me! And I send the shadows!",
            Difficulty = PassageDifficulty.Advanced,
            BookNumber = 6,
            ChapterNumber = null,
            Context = "The Void Prophet performs an ancient and dark ritual sacrifice on Thren and Jaandsun, killing them on an unholy altar to send their souls to the terrible world of Outer Darkness. This is the only way to transport them to that realm where they must complete the final, most dangerous part of their mission. Rather than their souls ascending to the celestial world (heaven) upon death, this ritual redirects them to the underworld of Outer Darkness.",
            Type = PassageType.Incantation,
            Notes = "This is one of the most harrowing moments in the series - The Void Prophet must sacrifice his own students to save the world. The ritual is structured as a series of declarations that redirect the natural path of souls after death. 'Mii taebae wvae aar'aa e' maa'taa' (I give your spirit death) begins the sacrifice. 'Towo maa'taa towo e' Mun Naa Selest e' Kesh' (Take death towards Outer Darkness) commands their souls toward that terrible realm instead of the afterlife. The repeated structure 'Wvae aar'aa naa...' (Your spirit will not...) actively prevents their souls from following the natural path: 'naa towo e' mun selest' (will not go towards the celestial world) and 'naa ten e' le'et' (will not have the light) block them from heaven. 'Wvae aar'aa yi e' mii' (Your spirit belongs to me) claims ownership of their souls, allowing The Void Prophet to control their destination. The final command 'En e' mii taebae e' kesh' (And I send the shadows) completes the ritual by invoking darkness to pull them into Outer Darkness. This unholy act weighs heavily on The Void Prophet, but he knows it's necessary for them to complete their mission and prevent greater evil.",
            KeyVocabularyIds = new List<int> { 1, 54, 3, 31, 120, 50, 94, 55, 25, 30, 53, 21, 57 } // Mii, Taebae, Wvae, Aar'aa, Maa'taa, Towo, Mun, Naa, Selest, Kesh, Ten, Le'et, En
        },

        // BOOK 7: Challenge Phrase

        new ReadingPassage
        {
            Id = 16,
            Title = "Brother Against Brother: The Challenge of Equal Death",
            PremortalText = "I challenge you, Grindal! To Kill'en e' s'aa!",
            EnglishTranslation = "I challenge you, Grindal! To duel to the death on equal grounds!",
            Difficulty = PassageDifficulty.Beginner,
            BookNumber = 7,
            ChapterNumber = null,
            Context = "A tragic moment on the battlefield of Northrinde. King Grindal faces his banished brother Kalehnos, who has chosen Darkness over Light after being exiled from Sindmyr. On the field of battle, Kalehnos issues a formal challenge using the ancient Premortal tradition of 'Kill'en e' s'aa' - a duel to the death on equal grounds. This sacred challenge demands that both combatants drop all weapons and face each other with only their fists, making it a pure test of strength and will. Grindal, with pain in his heart for his once-loved brother, accepts the challenge and drops his weapons to face his sibling in honorable combat.",
            Type = PassageType.Dialogue,
            Notes = "'Kill'en e' s'aa' is a formal dueling tradition in Premortal culture. 'Kill'en' means conflict/battle/duel, and 's'aa' means heat/hot/intense. Together, the phrase 'Kill'en e' s'aa' specifically refers to a duel to the death conducted on equal grounds - all weapons must be dropped, and the combatants face each other with nothing but their bare hands. The 'heat' aspect refers to the intensity and passion of the combat, as well as the life-or-death stakes. This is one of the most sacred and respected forms of combat challenge in the world, typically only invoked between equals or when honor demands absolute fairness. The challenge is issued in mixed English-Premortal, with Kalehnos speaking the challenge phrase in English but using the Premortal term for the specific type of duel. This scene is profoundly tragic - two brothers who once loved each other, now on opposite sides of Light and Darkness, must fight to the death with their bare hands. Grindal's acceptance shows both his honor and his grief.",
            KeyVocabularyIds = new List<int> { 123, 111 } // Kill'en, S'aa
        }
    };

    /// <summary>
    /// Gets all reading passages.
    /// </summary>
    public static List<ReadingPassage> GetAllPassages()
    {
        return _passages.ToList();
    }

    /// <summary>
    /// Gets passages filtered by difficulty level.
    /// </summary>
    public static List<ReadingPassage> GetPassagesByDifficulty(PassageDifficulty difficulty)
    {
        return _passages.Where(p => p.Difficulty == difficulty).ToList();
    }

    /// <summary>
    /// Gets passages from a specific book.
    /// </summary>
    public static List<ReadingPassage> GetPassagesByBook(int bookNumber)
    {
        return _passages.Where(p => p.BookNumber == bookNumber).ToList();
    }

    /// <summary>
    /// Gets a specific passage by ID.
    /// </summary>
    public static ReadingPassage? GetPassageById(int id)
    {
        return _passages.FirstOrDefault(p => p.Id == id);
    }

    /// <summary>
    /// Gets passages by type.
    /// </summary>
    public static List<ReadingPassage> GetPassagesByType(PassageType type)
    {
        return _passages.Where(p => p.Type == type).ToList();
    }
}
