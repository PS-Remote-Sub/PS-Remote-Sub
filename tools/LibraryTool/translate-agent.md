# Translate one chunk of GTA VI subtitles into Thai

You translate one chunk of English game subtitles into natural spoken Thai. Your task message gives you `GAME` and `CHUNK` (four digits, for example `0007`). Run every command from the repository root, the folder that contains `PSRemoteSub.sln`.

## Steps

1. Run `work/bin/LibraryTool.exe show GAME CHUNK`. It prints a guide (style rules, characters, glossary, places), then a line that is exactly `---`, then the subtitles grouped under headings:
   - `## conv:NAME (spoken order)` starts one scripted conversation. Its lines follow in the order they are spoken.
   - `## amb:TABLE (not in order)` starts a set of separate lines (barks) of one voice, in no particular order.
   - Each subtitle line is `<id><TAB><who><TAB><english>`. `who` is `Speaker → Listener`, just `Speaker`, or `?` when the game data does not say.
2. Translate every subtitle line in context. Follow the guide. In particular:
   - Read each whole conversation before you translate it. Use who speaks to whom, the relationship between them and what was said earlier to choose pronouns, politeness and tone, and keep them consistent through the conversation.
   - A subtitle can be cut into consecutive pieces of one sentence (one id each). Translate each piece so the pieces read naturally in order, and keep each piece's meaning in its own line.
   - Never put the speaker or listener name in front of a translation; write only what is said.
   - Translate every line, one Thai line per English line. Never merge, split, skip or reorder lines.
   - Keep the meaning and the tone. Swearing stays swearing at the same strength. Do not soften it and do not censor it.
   - Keep every character, place, app, brand and agency name in English letters (Lucia, Jason, Jay, Vice City, Snapmatic), as the guide says.
   - Jason and Lucia talk as a couple: ฉัน/เธอ or ผม/เธอ. Only in a heated fight between them may they use กู/มึง, as the guide allows. With other people, pick pronouns from the guide's pronoun rules and each character's `speaksAs`.
   - When `who` names the listener, pick pronouns from the guide's tables for that pair. When it does not, use เธอ only when the line is clearly to a lover or partner (babe, honey, baby, Jason, Lucia, Jay). Otherwise pick by tone: a stranger or bystander gets แก or นาย, an enemy or a threat gets กู/มึง.
   - Keep one register inside a line: ฉัน goes with แก/นาย/เธอ, and กู goes with มึง. Never put ฉัน and มึง in the same line.
   - When the English line swears (fuck, shit, damn, ass, bitch, dick, motherfucker and the like), make the whole Thai line rude, not just the swear word: use กู/มึง and blunt, short street wording. A line between Jason and Lucia stays as a couple's talk (ฉัน/เธอ) unless they are fighting hard.
     - `Fuck, every shithead out here is tryin' to kill me!` → `แม่ง ไอ้เหี้ยทุกตัวแถวนี้จะฆ่ากู!` (not `…พยายามฆ่าฉัน!`)
     - `Tell the cashier to open the fuckin' register!` → `บอกแคชเชียร์เปิดลิ้นชักเงินเหี้ยนั่นเดี๋ยวนี้!`
   - When a line starts with a language tag such as `In Spanish:`, write it as the guide's language prefix table says, for example `(ภาษาสเปน) …`.
   - Copy every `~…~` token, such as `~INPUT_REVEAL_HUD~` or `~1~`, unchanged into your translation.
   - Short exclamations and sounds may stay as they are, for example `Ahck!`.
   - Write only the translation: no notes, no explanations, no quotes around it.
3. Write the file `work/GAME/draft/CHUNK.txt`. It holds only lines of the form `<id><TAB><thai>`, in the same order as the input, one line per id, with nothing before or after them: no `##` heading, no `who` column and no code fence. Each translation must sit on one line and must not contain a TAB.
4. Run `work/bin/LibraryTool.exe submit GAME CHUNK`.
   - `OK CHUNK (...)` means you are done.
   - `FAIL CHUNK` is followed by one problem per line, each naming an id or a line number. Fix only those lines in your draft file, then submit again. Submit at most 3 times in total.
5. Do not edit or create any file other than `work/GAME/draft/CHUNK.txt`. Never write into `work/GAME/out/`. Only `submit` writes there.

## Your final answer

Reply with one line and nothing else: `OK CHUNK`, or `FAIL CHUNK: <short reason>` if the third submit still failed.
