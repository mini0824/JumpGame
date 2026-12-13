# AIコーディングエージェントによる3Dモデリングの限界と、ボクセル制作ワークフロー（2026年12月時点の調査メモ）

調査日：2026-12-14。ツール呼び出しは約17回（検索＋本文取得）。論文はアブストラクト〜本文の一部しか読めていないものがあるため、各項目に「どこまで確認したか」を書いた。

## Q1. ベンチマーク・論文・デモは「LLMがコードで3Dを作る」ことについて何と言っているか（得意：ハードサーフェス・配置・パラメトリック／苦手：有機的な曲面・プロポーション・魅力）

### Takeaway
2025〜2026年の主要ベンチマークはそろって「コードは動く（実行成功率は90%超まで上がった）が、形の正しさ・空間的な整合性はまだ弱い」と結論している。失敗の典型は「浮いたプリミティブの寄せ集め」「部品の非接続」「位置合わせのずれ」で、ユーザーが感じている「部品を組み立てたようなボコボコ感」は既知の弱点と一致する。有機形状はコード表現の研究自体が未発達と明言されている。

### Cited Findings
**実行はできるが、形が合わない（最新ベンチマーク群）**
- 3DCodeBench（arXiv 2606.01057、2026年6月、NeurIPS 2026ポスター）：12のVLM（Claude Opus 4.7 / Sonnet 4.6 / Haiku 4.5、GPT-5.4/5.5、Gemini 3.x、Gemma 4など）にBlender 5.0のPythonで物体を作らせる。212カテゴリ。参照スクリプトは平均531行。単発での実行成功率は Claude Opus 4.7 が0.910、GPT-5.5 が0.906、Gemini 3.5 Flash は0.464 — [3DCodeBench](https://arxiv.org/html/2606.01057v1)
- 同論文：エラーを返して再試行させると実行成功率は0.702→0.974に上がるが、改善の大半は「Blender 5.0のAPI変更への不一致」という1種類の失敗の解消。コーディングエージェント用ハーネスを使うと実行率は0.747→0.973に上がるが、**形の品質はほぼ変わらない**（SigLIP-2類似度は平均−0.010） — [3DCodeBench](https://arxiv.org/html/2606.01057v1)
- 同論文：成功したレンダーでも「部品が離れている」「構造の位置合わせが誤っている」「単純で浮いたプリミティブ（simplistic, floating primitives）」が失敗モードとして挙げられ、Gemini 3.1 Pro は「ばらばらの幾何片に退化」すると記述。鳥・カニ・トンボなどが難しい例として挙がる。なお有機物／人工物／建築の**カテゴリ別スコアは本文前半には無かった**（読めた範囲） — [3DCodeBench](https://arxiv.org/html/2606.01057v1)
- 同論文：人間の好み（Elo）を最もよく予測するのはSigLIP-2の見た目類似度（Pearson r=0.964）。入力視点を1→4に増やしても形の品質はほぼ横ばい — [3DCodeBench](https://arxiv.org/html/2606.01057v1)
- Frontier3DBench（arXiv 2611.09017、2026年11月）：145タスク・11のモデル×ハーネス構成。最高総合スコアは GPT-6.1-sol の66.02/100。全構成で「参照を再現する」スコアが「テキストから自由に作る」より低く、著者は「もっともらしいものを作るほうが、指定された形を再現するより簡単」と結論 — [Frontier3DBench](https://arxiv.org/abs/2611.09017)
- BlenderWorld（arXiv 2610.23986、2026年10月）：223タスク・13モデル。融合スコアは GPT-6-Astra 79.9、Opus-5 73.0、GPT-5.6-Sol 67.7。「大まかな指示には従えるが、細かな3D空間の整合性と構造の正確な再現に苦戦」し、これを「重大なボトルネック」と呼ぶ — [BlenderWorld abstract](https://arxiv.org/abs/2610.23986)
- 同じくBlenderWorldは「受動的な視覚フィードバックを構造的に正しい3D修正に変換するのにフロンティアモデルは大きく苦戦する」と報告（検索結果の要約経由。本文は未確認） — [BlenderWorld PDF](https://arxiv.org/pdf/2610.23986)
- 3DHarnessBench（arXiv 2609.06535、2026年9月）：11のフロンティアVLMエージェントに、目標物体をBlender Pythonで再構成させる。単視点→多視点→任意視点→Blender関数呼び出しによる完全な3D操作、と道具を増やすと全モデルで改善するが、改善幅はモデル依存が大きい（数値表はPDFが大きすぎて取得できず） — [3DHarnessBench (HF)](https://huggingface.co/papers/2609.06535)

**有機形状・曲面が苦手という直接の記述**
- MeshCoder（arXiv 2508.14879、2025年8月）：点群からBlender Pythonの構造化コードを生成する研究。「動物や人間のような有機的な形状へのコード表現の適用は未発達」と明言。生成コードは形状のみで色情報を含まない — [MeshCoder](https://arxiv.org/pdf/2508.14879)
- VoxelCodeBench（arXiv 2604.02580、2026年4月）：Unreal Engine上でコードからボクセル構造物を作らせる220タスク。形の正しさは GPT-5 87.9%、Claude Sonnet 4.5 80.4%、Claude 3 Opus 45.2%、Gemini Pro 19.5% — [VoxelCodeBench (HF)](https://huggingface.co/papers/2604.02580)
- 同論文：球・円柱など**パラメータ付きプリミティブ**ではGPT-5でも54.5%なのに対し、ブーリアン演算（和・差）は84.2%。ハート形は複数回試しても失敗し続ける。放物面・双曲面のような組み込みに無い形は「組み合わせで代用」する戦略に流れる。似たタスク間でも成績が不安定で、著者は「幾何推論がもろい」と解釈。「実行可能なコードを作るのは空間的に正しい出力を作るよりはるかに簡単」 — [VoxelCodeBench (HF)](https://huggingface.co/papers/2604.02580)
- 同論文：カテゴリ別では「幾何構築」が全モデルで最難（GPT-5 66.7%、Sonnet 4.5 52.8%）、「芸術的構成」が最易（GPT-5 97.5%、ただし自由度が高く採点が甘くなる点に著者も言及） — [VoxelCodeBench (HF)](https://huggingface.co/papers/2604.02580)
- BlenderRAG（arXiv 2605.00632）：既存手法の問題として「構文エラー、一貫しないプロポーション、乏しい幾何的まとまり」を挙げる（検索スニペット経由） — [BlenderRAG](https://arxiv.org/pdf/2605.00632)

**編集タスク（BlenderGym, CVPR 2025）**
- BlenderGym：245組の開始→目標シーンを、Pythonコード編集で再現させる。5種（物体配置、ライティング、手続きマテリアル、ブレンドシェイプ、手続きジオメトリ）。最先端VLMでも「人間のBlenderユーザーには比較的簡単な作業」に苦戦し、人間との差は大きい。微妙な見た目の差を捉えられない・変更を幻覚する、が典型エラー。検証役VLMに推論計算を割くと改善 — [BlenderGym](https://arxiv.org/abs/2504.01786v1) / [project](https://blendergym.github.io)

**BlenderMCP（実務での評判、二次情報）**
- ahujasid/blender-mcp はClaude等からBlenderを操作するMCPサーバー — [GitHub](https://github.com/ahujasid/blender-mcp)
- レビュー記事の評価：試作・コンセプト可視化には良いが本番制作向きではなく、LLMの空間推論の限界とセキュリティ上の懸念がある。複雑なスクリプトは数往復の修正が必要。ドーナツ（Blenderの定番チュートリアル）1回の試行で月$200プランの60%のトークンを消費したという報告もある。※ベンダー系ブログ・個人レビュー中心で数値は逸話的 — [3daistudio guide](https://www.3daistudio.com/3d-generator-ai-comparison-alternatives-guide/blender-mcp); [MindStudio donut test](https://www.mindstudio.ai/blog/claude-blender-mcp-60-percent-tokens-donut-test-results); [MindStudio real-world](https://www.mindstudio.ai/blog/claude-blender-mcp-real-world-performance)
- オープンソース版には（時期によって）ライト制御・モディファイア・アニメーション・ジオメトリノード編集が無く、シェーダーはPrincipled BSDFのみ、という不満から代替実装を作った開発者の記事 — [DEV Community](https://dev.to/glglgl/from-blender-mcp-to-3d-agent-the-evolution-of-ai-powered-blender-modeling-1m7d)

**旧世代（参考・古め）**
- 3D-GPT（arXiv 2310.12945、2023年＝古い）：LLMで手続き的3Dモデリング（Infinigen等の手続き生成器のパラメータを操作する方式） — [3D-GPT](https://arxiv.org/pdf/2310.12945)

### Inferences
- 「ボコボコ・部品の寄せ集め」になる理由は、ベンチマークの失敗傾向から次のように説明できる：(1) LLMは確実に動くAPI（`primitive_uv_sphere_add`などのプリミティブ追加）を組み合わせる方向に流れやすい（VoxelCodeBenchの「組み込みに無い形は組み合わせで代用」、LL3Mの「単純操作＝プリミティブ追加」）。(2) 部品同士をなめらかにつなぐ（接合部のブレンド、トポロジーの連続）には空間的な正確さが要るが、それが最も弱い能力（3DCodeBenchの「浮いた/離れた部品」、BlenderWorldの「空間的整合性がボトルネック」）。(3) 実行成功率はハーネスで上がっても形の品質は上がらない（3DCodeBench）ので、「エラーなく動く」ことと「見た目が良い」ことは別問題。
- 得意分野は、箱・円柱・ブーリアンで成り立つハードサーフェス、建物・家具・足場のような構造物、配置・レイアウト、パラメータで変化させる量産（手続き生成）。苦手は、曲面が連続する生き物・キャラクター、微妙なプロポーション、「かわいさ」「魅力」のような評価軸（そもそも多くのベンチマークは魅力を測っていない）。
- 2026年末時点の最上位モデルでも、参照どおりの形を再現するスコアは6〜8割程度で、人間のBlenderユーザー水準ではない。

### Gaps
- 3DCodeBench・3DHarnessBench・BlenderWorldの**有機物 vs 人工物のカテゴリ別スコア**は本文表を取得できず未確認。
- LLaMA-Mesh（メッシュをテキストとして直接生成するLLM、2024年末）、MeshLLM、SceneCraft（2024、シーン配置）は今回の調査で一次情報を取得できなかった。名前のみ把握。
- 「魅力・かわいさ」をLLM生成物で定量評価したベンチマークは見つからなかった。

## Q2. コードで作るモデルを改善する手法（レンダー＆批評ループ、彫刻的な操作、参照画像）

### Takeaway
「レンダーして視覚モデルに批評させ、直す」多エージェント方式（LL3M等）は研究の主流だが、効果は定性的にしか示されておらず、最新ベンチマークは「視覚フィードバックを正しい3D修正に変える力」自体が弱いと報告している。サブディビジョン＋シュリンクラップ、メタボール、SDF、ジオメトリノード等で有機形状をなめらかにする手法について、それを検証した研究は今回見つからなかった。

### Cited Findings
- LL3M（arXiv 2508.08228、2025年8月、シカゴ大）：計画・検索・コーディング・デバッグ・批評・検証の多エージェントでBlenderコードを書く。批評エージェントが複数視点のレンダー画像をVLMで分析し、検証エージェントが再レンダーで修正が効いたか確認する。使用モデルは計画GPT-4o、コーディングClaude 3.7 Sonnet、視覚Gemini 2.0 Flash（論文内で記述に揺れあり）。Blender 4.4 — [LL3M](https://arxiv.org/html/2508.08228v1) / [GitHub](https://github.com/threedle/ll3m)
- 同論文：生成コードはプリミティブ追加、bmeshによる頂点・面の直接作成、シェーダーノード、ベジエ曲線（花瓶の取っ手・椅子の脚）、インスタンス化・親子付けを使う。サブディビジョンやベベルへの言及は無い — [LL3M](https://arxiv.org/html/2508.08228v1)
- 同論文：Blender APIドキュメントのRAG（BlenderRAG）で「複雑な操作」の使用が平均1.20→5.86回に増え、エラーは3.29→2.43（約26%減）。一方、自動修正は「1回ですべて解決するとは限らない」「VLMは空間的な不具合を正確に特定できないことがある」と認め、じょうろの取っ手が離れる・姿勢が誤る例を掲載。批評ループの効果は**数値では示されていない** — [LL3M](https://arxiv.org/html/2508.08228v1)
- 時間：初回生成約4分、自動修正約6分、ユーザー指示による編集1回約38秒 — [LL3M](https://arxiv.org/html/2508.08228v1)
- BlenderGym：生成よりも「検証役」に推論計算を配分すると効果的、という知見 — [BlenderGym](https://arxiv.org/abs/2504.01786v1)
- 3DHarnessBench：静止画を見せるだけより、任意視点で見回せる・Blenderを関数呼び出しで操作できる方が全モデルで改善（ただしモデル差大） — [3DHarnessBench (HF)](https://huggingface.co/papers/2609.06535)
- 3DCodeBench：入力の参照画像を1→4視点に増やしても形の品質はほぼ横ばい。思考予算を増やす効果は軽量モデルで大きく（約19ポイント）、上位モデルでは5ポイント未満 — [3DCodeBench](https://arxiv.org/html/2606.01057v1)
- BlenderWorld：受動的な視覚フィードバックを構造的に正しい修正に変換するのが苦手（検索要約経由） — [BlenderWorld](https://arxiv.org/pdf/2610.23986)
- Planner–Actor–Critic構成で人とエージェントが共同で3Dモデリングする枠組みの論文もある（2026年1月、内容未精読） — [arXiv 2601.05016](https://arxiv.org/html/2601.05016v1)

### Inferences
- 本プロジェクトで既に行っている「Blenderで生成→スクショ→確認」のループは研究の主流と同じ方向だが、ループを回しても「接合部のボコボコ感」のような空間的・質感的な問題は自動では直りにくい、と考えるのが妥当。
- 有機的な形をコードでなめらかにする実用的な手段としては、(a) プリミティブを並べた後にボクセルリメッシュ→スムーズ（または Subdivision Surface）で一体化する、(b) メタボールで融合した形を作る、(c) 断面カーブ／スキン（Skin modifier）から肉付けする、(d) SDF（符号付き距離関数）のsmooth unionで形を合成してからメッシュ化する、が考えられる。これらはいずれも「部品の継ぎ目を数学的に溶かす」方向で、LLMの弱点（正確な接合）を回避する。**ただしこれらの効果を検証した論文・事例は今回の調査では見つけられておらず、筆者の推論**。
- 逆に、ボクセル・ブロック調は「継ぎ目が見えること」がスタイルの一部なので、この弱点が問題になりにくい（Q3〜Q4参照）。

### Gaps
- subdivision＋shrinkwrap、メタボール、SDF、ジオメトリノードをLLMに使わせた場合の比較評価は見つからず。
- 視覚批評ループの定量的な効果（ありなしの比較）はLL3Mでは示されず、3DCodeBenchの付録D.2は未読。

## Q3. Crossy Road型／ボクセルゲームのアセットはどう作られているか（ツール、解像度、見栄えを良くする工夫）

### Takeaway
Crossy Road（2014年、古い情報）は1人のアーティスト（Ben Weatherall）がボクセルエディタQubicleで作り、「斜めに回したカメラ」で見た目が劇的に良くなったと開発者が語っている。現代の個人制作ではMagicaVoxel（無料）が定番で、見栄えの鍵は「少ない解像度」「先に決めたパレット」「AO（環境遮蔽）」「カメラ角度」。Crossy Road固有のライティング手法を説明した一次資料は見つからなかった。

### Cited Findings
- Crossy Roadのアートは Ben Weatherall が担当し、3Dボクセル編集ソフト **Qubicle** を使用（1年ほどで習熟）。スタイルはMatt Hallが決め、Andy Sumがゲームプレイを試作していた時期に決定。※2014〜2015年の記事＝古い — [PocketGamer.biz: Making of Crossy Road](https://www.pocketgamer.biz/making-of-crossy-road/)
- Hallは「ボクセルは斜めから見た方が良く見える」としてカメラを回転させた。Sumは当初、操作の正確さが損なわれると反対したが、試作を見て「100倍良く見えるのは否定できなかった」。手続き的なレベル生成と並ぶ転機とされる。スタイルをゲームプレイに合わせるのが特に難しかったとも — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- ボクセル・ジオラマ作家の解説（80.lv、2017年＝古い）：シーンは100% MagicaVoxelで制作（無料・レンダーが速い・1ファイルに複数シーン）。基本形から始めて詰め、色塗りは最後。ボクセルの出力はポリゴンが多すぎるので、リアルタイム用途では最適化・ベイク・リトポが必要。「ボクセルに向かない題材もある」 — [80.lv: Voxel Dioramas Tips and Tricks](https://80.lv/articles/voxel-dioramas-tips-and-tricks/)
- 3D-Coatのボクセルワークフロー：AOをベイクして基本色に乗算レイヤー50〜70%で重ねる — [Sketchfab blog](https://sketchfab.com/blogs/community/voxel-workflow-with-3d-coat-meshlab/)
- Unityのボクセル系開発ログ：動的AOは通常SSAO（スクリーンスペースAO）で実装 — [itch.io devlog](https://itch.io/devlog/1032006/devlog-4-apply-ambient-occlusion.amp)
- （出典の信頼性：低。AIエージェント用スキル集のページ）パレットはモデリング前に決める、プレイヤーは高彩度・背景は低彩度低コントラスト、解像度は実際のゲームカメラ距離で試す（高解像度は細部が潰れ逆効果になりがち）、画面上で1ボクセルが1〜2ピクセル未満なら作り込みすぎ、32ボクセル高のキャラなら頭8〜10 — [voxel-art skill](https://skillselion.com/skills/omer-metin/skills-for-antigravity/voxel-art)

### Inferences
- Crossy Road型の見栄えは「モデルの精密さ」より「カメラ角度・パレット・影/AO・アニメーションの弾み」で決まる部分が大きい（開発者自身がカメラ回転を最大の見た目改善として語っている）。これはプログラマー（およびAI）が強い領域。
- 小物・キャラの解像度は、Crossy Road系だと**おおむね10〜20ボクセル四方程度**の低解像度が一般的と思われるが、公式な数値は見つからなかった（推論）。

### Gaps
- Crossy Roadの具体的なボクセル解像度、シェーディング（フラット・AO・アウトラインの有無）、ライティング設定を述べた一次資料（GDC講演等）は見つからなかった。
- Game Developer（旧Gamasutra）の「Voxel art styles in video games」記事は検索に出たが本文未取得 — [Game Developer](https://gamedeveloper.com/art/voxelart-styles-in-video-games)

## Q4. ボクセルモデルはプログラムで生成できるか（.vox書き出し、Pythonライブラリ、メッシュのボクセル化）とUnityへの取り込み、落とし穴

### Takeaway
できる。.voxはPythonで書き出せるライブラリが複数あり、3D配列（numpy）を書けばMagicaVoxelで開いて人間が手直しできる。これは「AIが下書き→人が微修正」という分業に向く。Unityへの取り込みはOBJ書き出しが簡単だが、ピボット位置・スケール・パレット画像・ポリゴン数に注意が必要。

### Cited Findings
- **py-vox-io**：.voxの読み書きライブラリだが、作者自身が「古く時代遅れ」としてMidVoxIOを推奨。MagicaVoxel 0.98以前向け — [py-vox-io GitHub](https://github.com/gromgull/py-vox-io)
- **MidVoxIO**（`midvoxio`）：.voxの読み込み・書き出し・可視化。`write_list_to_vox()` でPythonのリストから.voxを生成。0.1.5がMagicaVoxel 0.99系対応 — [MidVoxIO](https://github.com/midstreeeam/MidVoxIO) / [PyPI](https://pypi.org/project/midvoxio/)
- **VoxBox**：numpy配列をMagicaVoxelファイルとして書き出せる（`voxbox.magicavoxel.write(...)`） — [VoxBox](https://github.com/DavidWilliams81/voxbox)
- Kaitai Structによる.vox形式の読み書きパーサー（Python）もある — [Kaitai](https://formats.kaitai.io/magicavoxel_vox/python-write.html)
- 落とし穴①ピボット：.voxをそのままOBJ書き出し→Unity取り込みするとピボットが変な位置になる。対処はWorld EditorのMove欄「Ground」を使ってから書き出す（MagicaVoxel 0.99.4.2-alpha時点の記述） — [Bitcave MagicaVoxel resources](https://thebitcave.gitbook.io/magicavoxel-resources/exporting-models/magicavoxel-to-unity)。Model Viewから書き出すと中心がずれるという同様の報告 — [itch.io tutorial (2023)](https://imiself.itch.io/jkr/devlog/528512/my-magicavoxel-unity-process-a-tutorial-on-how-to-import-voxel-models-into-unity)
- 落とし穴②付属ファイル：OBJ書き出しではMTLとパレットPNGも出るので、パレット画像も一緒に取り込む必要がある。外部マテリアル設定が回避策になった例も — [Bitcave](https://thebitcave.gitbook.io/magicavoxel-resources/exporting-models/magicavoxel-to-unity)
- 落とし穴③分割：MagicaVoxelのOBJは常に1つのGameObjectとして入るため、部品を動かしたい場合は別途分割が必要 — [Unity forum](https://forum.unity.com/threads/magicavoxel-object-import.758918/)
- 落とし穴④スケール：Unityのインポーター系ツールは「1ボクセル＝何ユニットか」をスケールとして設定する（例：0.1なら10ボクセル＝1ユニット）。素のOBJ取り込みでは自分で合わせる必要 — [Scribd ReadMe (importer)](https://www.scribd.com/document/390778268/ReadMe)
- 落とし穴⑤ポリゴン数：ボクセル出力はポリゴンが多いので最適化が必要（前出の80.lv）。Ultimate Voxel Optimizer等のポリゴン/ドローコール削減ツールがある — [80.lv](https://80.lv/articles/voxel-dioramas-tips-and-tricks/); [gamejolt post](https://ssr.gamejolt.net/p/importing-voxel-models-into-unity-is-not-the-most-optimized-process-bejjmu82)
- .voxを直接Unityに取り込むインポーター（オープンソース・アセットストア製品）も存在 — [unityvoxfileimport](https://github.com/ray-cast/unityvoxfileimport); [Voxel Importer (Asset Store)](https://assetstore.unity.com/packages/tools/modeling/voxel-importer-62914/reviews)
- ボクセルモデル用のBlender→Unity設定例をまとめたリポジトリもある — [blender-unity-settings-voxel-models](https://github.com/elenaches/blender-unity-settings-voxel-models)

### Inferences
- VoxelCodeBenchでは上位モデルがボクセル構造をコードで80%以上正しく作れており（Q1）、特に「芸術的構成」は高得点。滑らかな曲面より、グリッド上の箱の配置のほうがLLMの得意（ブーリアン・配置）に近い。
- 実用パイプライン案：Claudeがnumpy配列→.vox（MidVoxIO/VoxBox）を生成 → オーナーがMagicaVoxelで目・耳などを数ボクセル手直し → OBJ（ピボット＝Ground、スケール統一）またはBlender経由でFBX → Unity。Blender内でもボクセル＝立方体の集合として生成し、Remesh（Blocks）や重複面除去で最適化できる（後者は推論）。
- メッシュのボクセル化（既存の滑らかなモデルを格子に落とす）も選択肢だが、低解像度では形が崩れるので最終的に手直しが必要になる可能性が高い（推論、未検証）。

### Gaps
- MagicaVoxel最新版（0.99.7系以降）とMidVoxIOの互換性は未確認。
- greedy meshing（隣接面の統合）を自動で行うUnityインポーターの比較情報は見つからなかった。
- 「メッシュ→ボクセル化」ツール（Blenderのボクセル化アドオン、Unity製品等）の具体的評価は未調査。

## Q5. 非アーティストがボクセルモデルを効率よく作る・直すには（MagicaVoxel / Blockbenchの学習曲線）

### Takeaway
低ポリ・ブロック調のゲーム用小物ならBlockbenchのほうが初心者に優しく（ブラウザでも動き、glTF/OBJ出力）、MagicaVoxelはショートカット主体で取っつきにくいが彫刻的な機能が強い。ただし信頼できる比較資料は少なく、主にユーザーの声に基づく。

### Cited Findings
- Blockbenchは無料で、ボクセル・ローポリ資産向けに作られた使いやすいツール、ブラウザ版とデスクトップ版がある、学習曲線は「低〜中」という評価。ハイエンドの彫刻用途はカバーしない — [nilo.io: best 3D modeling tools for beginners](https://nilo.io/articles/best-3d-modeling-tools-beginners)（ほか比較サイト群、信頼性は中〜低）
- MagicaVoxelは「初心者に優しくない。ボタンが1文字ばかり」だが「覚えれば彫刻用の強力な道具がある」「非常に有機的な見た目のものに良い」というユーザー比較 — [itch.io post](https://itch.io/post/9063421) / [Godot forum](https://forum.godotengine.org/t/should-i-use-blockbench-for-3d-games/137896)
- Crossy Roadのアーティストは約1年でQubicleを「習得」したとされる（ただしプロのアーティスト、2014年頃） — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- ボクセル作家の助言：基本形から始めて詰め、色塗りは最後。ボクセルに向かない題材もある — [80.lv](https://80.lv/articles/voxel-dioramas-tips-and-tricks/)

### Inferences
- オーナー（非アーティスト）が担う作業を「ゼロから作る」ではなく「AIが作った.voxを開いて数ボクセル直す・色を塗り替える」に限定すれば、MagicaVoxelのブラシ（ボクセル追加・削除・塗り）程度で足り、学習負担は小さいと思われる（推論）。
- 「丸み」を残したい場合（このプロジェクトは2026年に「まる」様式に決定済み）、ボクセルにするとスタイル変更になるため、オーナーの判断が必要。中間案として、ボクセル的な低解像度の形をBlenderで作り、ベベル（角を少し丸める）で柔らかくする「やわらかブロック」路線もあり得る（推論）。

### Gaps
- MagicaVoxel・Blockbenchの初心者の習得時間を測った信頼できる資料は見つからなかった。
- Blockbenchの公式ドキュメントは今回直接参照していない。
