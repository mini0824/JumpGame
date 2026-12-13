# 3DCGアニメと動画生成AIの作り方、そしてゲーム用3D素材に使えるか（2026年12月時点の調査メモ）

調査日：2026-12-14。対象は主に2025〜2026年の情報。古い情報には【旧情報】と付けた。比較記事の多くはツール販売会社やまとめサイトが書いたもの（一次情報ではない）なので、料金や規約は公式ページで最終確認が必要。

---

## Q1. 日本の3DCGアニメ（ポリゴン・ピクチュアズ、オレンジ、サンジゲンなど）と海外のデフォルメ3Dはどう作られているか。2026年はどこまで手作業で、AIはどう使われているか

### Takeaway
3DCGアニメの中心は今も「人間のアーティストが3ds Max／Maya などで手作業でモデル・動き・トゥーン調の見た目を作る」工程。大手は自社独自のツールや流れを差別化の武器にしている。AIは背景・彩色・仕上げの一部などの「補助」で試されている段階で、試した現場からは「全部AIにすると作業がかえって増えた」という声も出ている。

### Cited Findings
- ポリゴン・ピクチュアズ社長（2025年12月のインタビュー）は、強みとして「組織力」「理路整然とした制作手法」「テクノロジーによる効率と表現力」を挙げている。社内に開発専任のメンバーが数十人いて、アニメらしい表現のための技術開発を続けている — [アニメ！アニメ！ 2025/12/11](https://animeanime.jp/article/2025/12/11/94374.html)
- 同インタビューでは、手描きらしく見せるために、モデルの出来やアニメーターの腕に加えて、CGならではの工夫で「線のバリエーション」と「影のニュアンス」を作り込んでいると話している。独自のソフトやツールを作り、「うちのアプリケーション、うちのパイプラインでしか出せない」水準を目指しているとも述べている — [アニメ！アニメ！ 2025/12/11](https://animeanime.jp/article/2025/12/11/94374.html)（確認できたのは1ページ目だけ。AIについての発言があるかは未確認）
- 【旧情報】サンジゲンは3ds Maxを本格的に導入し、その決め手は「キャラクタースタジオ」（人型の骨組みと動きを付ける機能）だった。Pencil+（線とセル調の影を出す3ds Max用の追加ソフト）はバージョン2から使っている。作例は『劇場版 機動戦士ガンダム00』『ラブライブ!』 — [CGWORLD Pencil+3連載 第1回](https://cgworld.jp/regular/pencil+3-vol1.html)、[第4回](https://cgworld.jp/regular/pencil+3-vol4.html)
- 【旧情報 2018年】Pencil+ 4は「3ds Maxでセル調の映像を作るときのほぼ標準の追加ソフト」と紹介されている。アニメ独特の光の当たり方は、3ds Maxの普通のライティングでは再現しにくいとも指摘されている — [CGWORLD 2018年5月号](https://cgworld.jp/feature/201805-cgw228hs-pencil4.html)、[CGWORLD 第2回](https://cgworld.jp/regular/pencil+3-vol2.html)、[CGWORLD 用語集 Pencil+](https://cgworld.jp/terms/Pencil+.html)
- AIを使ったアニメの実例：TVアニメ『ツインズひなひま』（制作：KaKa Creation）の1話。キャラの静止画の連番は約3万枚（途中の素材を含めると10万枚以上）。そこから1万〜1万5千枚を選び、Stable Diffusionで仕上げ、AnimateDiffでガタつきを抑え、アニメーター5人と演出1人の計6人が手で直し、After Effectsでタイミングを整えた。AIに動きそのものを作らせると「気持ちの悪い」動きになるため、静止画の連番から作る方法を選んだ — [ITmedia 2025年6月](https://www.itmedia.co.jp/news/article/2506/05/1250605048/2)
- 同じ取り組みでは、作業量は「普通のTVアニメと変わらない労力」だった。3DCGの連番をAIで変換する方法は、手描きアニメと比べて「作業が純増してしまった面」があったと報告されている。一方、背景美術は一から描くと約1時間かかるところ、AIで変換した絵を直す方法なら10〜15分で済むと説明されている — [ITmedia 2025年6月](https://www.itmedia.co.jp/news/article/2506/05/1250605048/2)
- 東映アニメーションは、PFN（Preferred Networks）の画像変換技術を使った「Scenify」で、約5分の実験映像『URVAN』の背景美術を作った。社内の美術課（背景担当）と技術開発の部署が一緒に取り組んだ — [gamebiz](https://gamebiz.jp/news/290911)（記事の日付は未確認。おそらく2025年より前）
- 業界全体の見方として、2025年9月時点でアニメのTVシリーズや映画でのAIの役割は「かなり限定的」で、使い道は狭く、アーティストの作業を補う形にとどまるとされている — [Life in the Machine (Substack)](https://lifeinthemachine.substack.com/p/the-current-state-of-ai-in-animation)（個人ブログ）
- DLEの小野亮CEOは、AIは「作業を減らす道具」ではなく「制作を支える道具」として使うべきだと話している — [gamebiz 特集](https://gamebiz.jp/news/428659)
- 経済産業省・文化庁などの研究会は、2024年7月にゲーム・アニメ・広告での生成AIの使い方と法律上の注意点をまとめた報告書を出している — [経済産業省 報告書PDF](https://www.meti.go.jp/policy/mono_info_service/contents/ai_houkokusyo_set.pdf)

### Inferences
- 3DCGアニメが「手描きっぽく」見えるのは、AIのおかげではなく、トゥーン調の見た目を作る仕組み（線を引く処理、影を2〜3段に分ける塗り方、法線の調整など）と、それを使いこなす人の手作業によるもの。このプロジェクトの「まる」様式の見た目作りにもそのまま当てはまる。
- 2026年時点でスタジオがAIを本格的に使っているのは「背景」「彩色」「仕上げ」「中割り」の補助。モデリングやリギング（骨組み付け）、演技づけをAIに任せたという大手の事例は見つからなかった。

### Gaps
- ポリゴン・ピクチュアズ、オレンジ、サンジゲンが2025〜2026年に使っているソフト名と手作業の割合は、一次情報で確認できなかった（インタビューの2ページ目以降は読めていない）。オレンジがAIを公式に使っているという情報も見つからなかった。
- 海外のデフォルメ3D（Pixar／Sony『スパイダーバース』系、Blenderを使う独立系スタジオ）の2026年の制作フローは、今回の調査範囲では一次情報を集められなかった。
- 「京都アニメーションは繰り返しの多い作画・彩色だけにAIを使っている」という話は、まとめ記事にしか出てこず、裏付けが取れなかったので採用しない。

---

## Q2. 動画生成AI（Sora 2、Veo 3.x、Kling、Runway など）はどう動いているか。一貫性の限界と、商用利用の規約

### Takeaway
動画生成AIは「ノイズから少しずつ映像を浮かび上がらせる」拡散モデル（今は主にTransformerという仕組みを中心に使う）で、出力されるのはあくまで「絵が並んだ動画」。中に3Dの形やデータを持っていないので、長い動画や視点が変わる場面では形や見た目が崩れやすく、ゲームで使える3Dモデルは出てこない。なお Sora は2026年に終了済み（アプリは4月26日、APIは9月24日）。

### Cited Findings
**仕組みと限界**
- 今の動画生成AIの中心は「Diffusion Transformer（DiT）」。昔の拡散モデルで使われていたU-Netという仕組みの代わりにTransformerを使う。時間方向に注意を向ける処理（前後のフレームを見比べる処理）で、フレーム同士のつながりを保っている — [arXiv 2506.05284](https://arxiv.org/html/2506.05284v1)、[arXiv 2505.21996](https://arxiv.org/html/2505.21996v2)
- 限界その1：一度に覚えておけるフレーム数に上限があるので、一度映った場所に戻ると前と違う景色になりやすい（以前作った場面を忘れる） — [arXiv 2506.05284](https://arxiv.org/html/2506.05284v1)
- 限界その2：前のフレームから次を作る方式なので、小さなずれが積み重なって大きくなる — [arXiv 2603.03482 (PERSIST)](https://arxiv.org/pdf/2603.03482v1.pdf)
- 限界その3：今のモデルは環境を3Dとして表すデータを基本的に持っておらず、3Dとしての辻褄は暗黙に推し量るしかない — [arXiv 2506.05284](https://arxiv.org/html/2506.05284v1)、[arXiv 2603.03482](https://arxiv.org/pdf/2603.03482v1.pdf)
- 対策として「形を手がかりにした空間の記憶」や「3Dの追跡」を加える研究が2025〜2026年に出ている（PERSISTは、戻ったときの見た目の一致や3Dとしての辻褄が大きく良くなったと報告） — [arXiv 2603.03482](https://arxiv.org/pdf/2603.03482v1.pdf)。Google の Genie 3（操作に反応する「ワールドモデル」）にも触れている論文はあるが、仕組みの詳細は確認できなかった — [arXiv 2604.08995](https://arxiv.org/html/2604.08995v2)

**各サービスの状況と規約**
- **OpenAI Sora**：2026年3月24日に終了を発表。理由は説明されていない。Axiosは「会社として取り組む範囲を絞るため」と報じている — [Axios](https://www.axios.com/2026/03/24/openai-discontinue-sora-video-app)、[Engadget](https://engadget.com/ai/openai-is-shutting-down-its-sora-video-generation-app-211023358.html)。OpenAIのヘルプページによると、Webとアプリは2026年4月26日、APIは2026年9月24日に終了。終了後は利用データを完全に削除する — [OpenAI Help Center](https://help.openai.com/en/articles/20001152-what-to-know-about-the-sora-discontinuation)。Disney との提携も取りやめになった — [CBS News](https://www.cbsnews.com/news/sora-ai-openai-discontinues)
- **Google Veo 3.1**：2026年1月から Gemini API と Vertex AI で使える。作った映像には SynthID が埋め込まれる。SynthID は目には見えない電子透かしで、動画の各フレームの画素に直接入る — [Google公式ブログ](https://blog.google/innovation-and-ai/technology/developers-tools/veo-3-1-gemini-api/)、[Google DeepMind SynthID](https://deepmind.google/technologies/synthid/)。Gemini APIの追加規約（2025年10月7日時点の旧版）では、作られたコンテンツの所有権を Google は主張しない。ただし同じような内容を他の人向けに作る権利は Google に残る — [Gemini API Additional Terms（アーカイブ）](https://ai.google.dev/gemini-api/terms-archive/terms_10_07_25)。Geminiアプリで作ったメディアには必ず SynthID が入る。画面に見える透かしの設定とは別物 — [Google ヘルプ](https://support.google.com/gemini/answer/17405358?hl=en)
- **Kling（中国のKuaishou）**：無料プランは個人の非商用利用に限られ、透かしも付く。有料プラン（Standard／Pro／Premier）は商用利用でき、透かしも消える。ただし「Klingと競合するサービスを作ること」は禁止 — [Photutorial](https://photutorial.com/kling-ai-review/)、[GlobalGPT](https://www.glbgpt.com/hub/can-i-use-kling-ai-for-commercial-use/)（どちらもまとめ記事。公式規約の原文は未確認）
- **Runway**：無料プランで書き出すと透かしが付き、Standardプラン以上なら付かない。「無料プランでも商用利用できる」とする記事と「無料プランは非商用のみ」とする記事があり、食い違っている。標準の規約では、入力した素材や出力した映像を Runway がAIの学習に使える — [terms.law Runway](https://terms.law/ai-output-rights/runway/)、[licenseorg](https://licenseorg.com/blog/ai-video-licensing-2026)（どちらも二次情報）
- 共通の注意点：「商用で使ってよい」という許可と「著作権を持っている」ことは別の話。AIだけで作ったものに著作権が認められるかどうかは、2026年時点でもはっきりしていない — [Coverr](https://coverr.co/blog/is-ai-generated-video-copyright-free-2026)、[licenseorg](https://licenseorg.com/blog/ai-commercial-use-guide-2026)

### Inferences
- 動画生成AIが作るのは「見た目だけの映像」。ゲームに必要な3Dの形、骨組み、当たり判定、ループするアニメーションは含まれない。ゲームに使えるのは、タイトル画面の動く背景、宣伝動画、絵コンテ代わりの動く参考資料くらい。
- Soraのように、サービスそのものが1年もたずに終わることがある。作ったものを後で作り直せないかもしれないので、元データと、そのとき使った規約の写しは自分で保存しておくべき。

### Gaps
- Veo 3.1 の商用利用条件を、2026年12月時点の Google 公式規約で確認できなかった（まとめ記事どうしで「Vertex AI なら可」「プレビュー版の製品は不可」などと食い違っている）。
- Kling と Runway の公式規約の原文は読めていない。Runway の無料プランで商用利用できるかどうかは決着していない。
- 2026年後半の最新モデル（Veo の次の版、Kling 3.x、Runway Gen-4.5以降など）の性能は今回調べていない。

---

## Q3. 画像や動画からUnityで使える3Dやアニメーションを作る実用的なAIツール（自動リギング、動画からのモーション取得）と、料金・ライセンス

### Takeaway
「画像→3Dモデル」（Meshy、Tripo、Hunyuan3D）、「自動で骨組みを付ける」（Mixamo、AccuRIG、Meshy／Tripoのリギング機能）、「動画→モーション」（Rokoko Vision、Move AI、Cascadeur）は、どれも2026年に実際に使えて安い。ただ、出てくるのは「たたき台」で、ポリゴンの並びの整理、テクスチャの確認、当たり判定、軽量化などは人の手直しが必要。「動画→動く3Dモデル（4D生成）」はまだほぼ研究段階。

### Cited Findings
**画像・文章→3Dモデル**
- **Meshy**（料金ページ、2026年12月に確認）：無料プランは月100クレジット（最大10個）。作ったものは **CC BY 4.0**（クレジットを表記すれば商用利用可）。有料プラン（Pro／Premium／Ultra／Studio）は作ったものが自分のもので非公開。リギングとアニメーションは全プランに含まれる（アニメーション数は無料20種類、有料500種類以上）。料金は、料金カードがクリスマスセール価格で、比較表とは数字が違う（例：Pro は月¥1,850 と ¥3,084）ので、買う前に再確認が必要 — [Meshy Pricing](https://www.meshy.ai/pricing)
- **Tripo**：Rigging 2.5 などで骨組みとウェイト（各頂点がどの骨にどれだけついていくか）を自動で作る。APIの料金は1モデル約$0.10〜$0.30、自動リギングは$0.25とされる — [gitconnected](https://levelup.gitconnected.com/building-game-ready-3d-assets-fast-the-best-ai-generators-for-production-workflows-in-2026-f1f725ff5df0)、[andrew.ooo](https://andrew.ooo/answers/best-ai-3d-model-generators-for-game-assets-2026/)（二次情報）
- **Hunyuan3D（Tencent）**：重みが公開されているモデル。Hunyuan3D Studio はゲームで使える素材を作るまでを一通りこなすAIの流れとして論文になっている — [arXiv 2509.12815](https://arxiv.org/html/2509.12815v1)。公開版（2.1）は EU・英国・韓国では使えないライセンス — [andrew.ooo](https://andrew.ooo/answers/best-ai-3d-model-generators-for-game-assets-2026/)（二次情報）
- 中心になる素材や動くキャラクターは、普通はポリゴンの並び直し（リトポロジー）、UV（テクスチャの貼り方）とテクスチャの確認、リギング、当たり判定、LOD（距離に応じて軽いモデルに切り替える仕組み）、ゲーム内でのテストが必要 — [andrew.ooo](https://andrew.ooo/answers/best-ai-3d-model-generators-for-game-assets-2026/)

**自動リギング**
- **Mixamo（Adobe）**：Adobe IDがあれば無料（Creative Cloudの契約は不要）。キャラクターとアニメーションは個人・商用・非営利でロイヤリティなしで使え、ゲームにも使える。ただし元のファイルを再配布することと、AIの学習に使うことは禁止。自動リギングは二足歩行の人型だけ — [Adobe Mixamo FAQ](https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html)、[Adobe Community FAQ](https://community.adobe.com/t5/mixamo-discussions/mixamo-faq-licensing-royalties-ownership-eula-and-tos/td-p/13234775)。2026年の時点で、公式な更新はなく「動くが手入れされていない」とする第三者の記事がある — [Cinevva 2026](https://app.cinevva.com/guides/free-character-animations-rigging)
- **AccuRIG 2（Reallusion）**：Windows用で無料。FBX／USDで書き出すには無料の ActorCore アカウントが必要 — [Cinevva 2026](https://app.cinevva.com/guides/free-character-animations-rigging)（商用条件は未確認）

**動画からモーションを取る（AIモーションキャプチャ）**
- **Rokoko Vision 3.0**：2026年7月16日に公開。カメラ1台で撮った動画からモーションを取るAIの仕組みを作り直し、ブラウザで使う Rokoko Create に入った — [Rokoko 公式](https://www.rokoko.com/insights/introducing-rokoko-vision-3-0)。料金は月ごとの処理秒数で決まり、無料のBasicは月30秒、有料は月600／3,000／15,000秒 — [Rokoko Pricing](https://rokoko.com/pricing/)（ドル建ての金額は地域ページで違うため未確定）
- **Move AI**：Move One（iPhoneアプリ、カメラ1台、1人だけ）と、見積もり制の Move Pro／Move Live がある。クレジット制で、動画1秒あたり6クレジット（s1モデル）か12クレジット（s2モデル）を使う — [Move AI docs](https://docs.move.ai/knowledge/move-ai-pricing-plans-credits)、[Move AI Pricing](https://www.move.ai/pricing)
- **Cascadeur**：物理の計算とAIで動きを作るソフト。AutoPosing（少ない操作で自然なポーズを作る）、中割りの自動生成、Video Mocap（画像や動画からポーズを読み取る）がある。Video Mocap は2023年にアルファ版として入り、ポーズが動画と完全には一致しないことがあると公式ヘルプにある — [Cascadeur Help](https://cascadeur.com/help/category/203)、[CG Channel 2023](https://www.cgchannel.com/2023/05/nekki-releases-cascadeur-2023-1/)。年額の Indie／Pro を買うと、契約が終わってもそのバージョンを使い続けられる（パーペチュアル） — [Cascadeur Plans](https://cascadeur.com/plans)。料金は Indie 月$19前後、Pro 月$25前後とする情報があるが、まとめサイトによって違う — [Toolradar](https://toolradar.com/tools/cascadeur/pricing)

**動画→動く3D（4D生成）**
- 2025〜2026年の研究として V2M4（動画1本から動くメッシュをglTFで出す）、ActionMesh（動画や文章から、フレーム間で構造が変わらない動く3Dメッシュを作る）、DriveAnyMesh（骨組みなしで、動画を手本に頂点を動かす）、Motion 3-to-4 などがある — [V2M4](https://arxiv.org/html/2503.09631v2)、[ActionMesh](https://arxiv.org/html/2601.16148v1)、[DriveAnyMesh](https://arxiv.org/html/2506.07489v1)、[Motion 3-to-4](https://arxiv.org/html/2601.14253)。どれも論文で、誰でも使える製品にはなっていない

### Inferences
- このゲーム（「まる」様式、二足歩行の人型ではない動物キャラ）では、Mixamo と AccuRIG は人型にしか使えないので、主役キャラにはたぶん合わない。動物キャラは Blender で骨を自分で付けるか、Tripo／Meshy の四足・汎用のリギングを試すことになる。
- 「長押し→ジャンプ」のように動きが単純で決まった型のゲームでは、動画からモーションを取るより、Unity のコード（伸び縮み・バネの動き）や Blender の手付けアニメのほうが、思った通りで軽く作れる可能性が高い。
- AIの3Dモデルは形が細かすぎたり、平らな面がガタガタしたりしやすい。今の作り方（Blenderのスクリプトで、きれいでシンプルな形を作る方法）とは見た目の性質が違うので、混ぜると見た目のタッチがそろわなくなる危険がある（ART_DIRECTIONの「タッチの不統一を避ける」に注意）。

### Gaps
- Tripo、Hunyuan3D、Rodin、Kaedim の2026年12月時点の公式料金と、作ったものの権利の条件は、公式ページで確認できていない。
- AccuRIG 2 の商用利用の条件、Cascadeur の Video Mocap が2026年にどのプランに入っているかは未確認。
- Meshy の自動リギングが四足や、人型ではないデフォルメキャラにどこまで対応しているかは未確認。

---

## Q4. 結論：ひとりで開発する人にとって、今AIに本当に任せられる部分と、まだ人のアーティストが必要な部分

### Takeaway
AIに任せられるのは「たたき台」「参考資料」「量の多い背景物の初稿」「人型の骨組みとよくある動き」「宣伝用の動画」。人がやるべきなのは「見た目の様式を決めてそろえること（トゥーン調の見た目、線、色）」「主役キャラの形と動きの気持ちよさ」「ゲームで使える形への最終調整」「規約の確認」。プロのアニメスタジオでも、AIは補助にとどまり、表現の中心は人が作っている。

### Cited Findings
- プロの現場でも、AIで動きそのものを作ると不自然になるので人が作った連番を土台にしていて、全体の作業量は減らなかった — [ITmedia 2025年6月](https://www.itmedia.co.jp/news/article/2506/05/1250605048/2)
- 大手の3DCGスタジオが強みにしているのは、独自のツールや流れ、線と影の作り込み — [アニメ！アニメ！ 2025/12/11](https://animeanime.jp/article/2025/12/11/94374.html)
- AIで作った3D素材をゲームに入れるには、リトポロジー、UV、リギング、当たり判定、LOD、ゲーム内テストが必要になることが多い — [andrew.ooo](https://andrew.ooo/answers/best-ai-3d-model-generators-for-game-assets-2026/)
- 動画生成AIは3Dのデータを持たないので、形が一貫しない — [arXiv 2506.05284](https://arxiv.org/html/2506.05284v1)
- サービスが突然終わることがある（Sora は発表から約6か月でAPIまで終了） — [OpenAI Help Center](https://help.openai.com/en/articles/20001152-what-to-know-about-the-sora-discontinuation)

### Inferences
- **AIに任せてよい部分**
  - アイデア出しや見た目の参考画像
  - 背景に置く小物の形の初稿。ただしこのプロジェクトの様式に合わせて直す前提
  - 人型キャラの骨組み付けと、よくある動き（Mixamo）
  - 歩く・走るなど一般的な動きを動画から取ること（Rokoko Vision の無料枠で試せる）
  - 宣伝動画やトレーラーの素材（ただし規約と透かしに注意）
- **人の判断と手作業が必要な部分**
  - 見た目の様式を決めて全体をそろえること（「AIっぽくない」はここで決まる）
  - 主役キャラの形・色・表情
  - ジャンプの「溜め」と「着地」の気持ちよさ（コードとアニメーションの調整）
  - スマホ向けの軽量化（ポリゴン数、テクスチャサイズ）
  - 当たり判定
  - 規約・ライセンスの確認と記録
- **就活のポートフォリオとして**：AIで作った素材を使う場合、「どこをAIで作り、どこを自分で直したか」を説明できるように `docs/LEARNING.md` と `docs/DECISIONS.md` に残しておくと評価されやすいはず（これは推論。採用側の評価基準の調査は今回の範囲外）。
- 無料の Meshy で作ったものは CC BY 4.0 なので、ゲームに使う場合はクレジット表記が必要になる。

### Gaps
- ゲーム会社の採用担当がAI生成素材を含むポートフォリオをどう評価するかは、今回調べていない（別の調査担当の範囲の可能性あり）。
- 日本の著作権法で、AI生成物を使ったゲームを作品として提出・公開するときの扱いは、経済産業省・文化庁の報告書があることだけ確認し、中身は読めていない。
