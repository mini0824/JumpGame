# AI 3D生成ツール（テキスト／画像→3D）比較：かわいい・おもちゃ風・まるっこい小物とキャラ向け（2026年12月時点）

調査日：2026-12-14。前提：日本在住のソロ開発者（アート専門ではない）、Windows＋Blender 5.3＋Unity 6.3 URP。作りたいもの：食べ物・キノコ・花・アニメ調のガチョウなど、まるいおもちゃ風の小物とキャラ。
注意：比較記事の多くはツール会社自身のブログ（Meshy・Tripo・3D AI Studio・Sloyd）か、料金まとめサイト（costbench など）。中立的な検証は少ない。価格は記事ごとに食い違うため、使う前に公式の料金ページで確認すること。

## Q1. 現在の主要ツールはどれか（入力・出力・スタイル用モード・価格・小物の品質）

### Takeaway
2026年の有料クラウド系の中心は Meshy・Tripo・Rodin（Hyper3D）の3つ。オープンソースで自分のPCで動かすなら Hunyuan3D（2.x は公開済み。3.x はクラウド中心）と Microsoft の TRELLIS.2（MIT）が代表。どれが一番かは記事によって違い、決定的なベンチマークはない。小さなデフォルメ小物では「2〜3個のツールで同じ画像を試して比べる」のが各記事に共通するおすすめ。

### Cited Findings
**全体の位置づけ（どれも2026年の記事）**
- 比較記事の評価は割れている。ある Medium のレビューは Tripo を総合1位とし、DEV Community のガイドは Tripo を「ゲーム開発者向け1位」（自動リグ付け、きれいなトポロジ）とした。一方で別の検証者は Rodin を1位にしている — [Medium: Best AI 3D model generators in 2026](https://medium.com/ideas-with-wings/best-ai-3d-model-generators-in-2026-tripo-ai-vs-meshy-rodin-kaedim-and-more-7eea7b05eb11); [IndieHackers: tested 9](https://www.indiehackers.com/post/best-ai-3d-model-generator-in-2026-i-tested-9-of-the-best-and-here-is-what-i-found-70ecab1a0a)
- Meshy は「最も知名度が高い」「テクスチャ生成が強い」「Blender／Unity プラグインがあり、試行の速さが売り」と評されている — [Krea: best AI 3D model generators 2026](https://www.krea.ai/blog/best-ai-3d-model-generators-2026); [All3DP](https://all3dp.com/2/ai-generated-3d-model-best-tools/)
- Hunyuan3D は「2026年に無料で使えるものの最有力」「オープンモデルの最有力」と評されている。ただし自分のPCで動かすにはGPUが必要。TRELLIS 2 などは Linux と 24GB の GPU が必要だという指摘もある — [IndieHackers](https://www.indiehackers.com/post/best-ai-3d-model-generator-in-2026-i-tested-9-of-the-best-and-here-is-what-i-found-70ecab1a0a); [3D AI Studio: best tool 2026](https://www.3daistudio.com/3d-generator-ai-comparison-alternatives-guide/best-3d-generation-tools-2026/best-tool-for-generating-3d-models-with-ai-2026)
- 複数のモデルを1つの月額で使える「まとめ型」サービス（3D AI Studio など）を勧める記事もある。ただしその記事自体が 3D AI Studio のもの — [3D AI Studio: Hitem3D vs Meshy vs Tripo](https://www.3daistudio.com/blog/hitem3d-vs-meshy-vs-tripo-comparison)

**Meshy（公式ドキュメントで確認）**
- 個人向けプランは Free／Pro／Premium／Ultra、チーム向けは Studio／Enterprise。Free は月100クレジット。Pro は月$20で1,000クレジット、API あり、アセットの私的所有、同時10タスク — [Meshy docs: Pricing and credits](https://docs.meshy.ai/en/webapp/pricing); [Meshy pricing](https://meshy.ai/pricing)
- 消費クレジット：Image-to-3D は Meshy 7.5／7.1／6 で20、Ultra 2K／4K で25、Meshy 6 Lite で10。テクスチャ付き生成は＋10、Smart Topology は15、AI テクスチャは10（8Kは15）、Model Edit は20、リメッシュ・リグ付けは0 — [Meshy docs](https://docs.meshy.ai/en/webapp/pricing)
- 「Add Low-Poly」オプションがある（Meshy 7.5 で10クレジット。作れなかったら返金）— [Meshy docs](https://docs.meshy.ai/en/webapp/pricing)
- 書き出し形式は FBX／OBJ／GLB。第三者のまとめによると、ボクセル風のスタイルと、ポリゴン数を調整できるローポリモードがある — [Rosebud: AI tool stack for voxel games 2026](https://lab.rosebud.ai/blog/ai-tool-stack-voxel-games-2026)

**Tripo**
- 有料プランは「クリーンな四角ポリゴン中心のトポロジ」と自動リグ付けが売り — [3D AI Studio](https://www.3daistudio.com/blog/hitem3d-vs-meshy-vs-tripo-comparison); [Medium](https://medium.com/ideas-with-wings/best-ai-3d-model-generators-in-2026-tripo-ai-vs-meshy-rodin-kaedim-and-more-7eea7b05eb11)
- 見た目を Lego／Voxel／Voronoi 風に変える「Stylization」機能がある — [Tripo: AI model stylization](https://www.tripo3d.ai/features/ai-model-stylization)
- 価格は情報源によって違う。Pro は月$15.90〜$19.90（月3,000クレジットという記載あり）、無料枠は月200〜300クレジット。公式の料金ドキュメントは今回 403 エラーで直接読めなかった — [costbench: Tripo](https://www.costbench.com/software/ai-3d-generation/tripo-ai/); [toolradar](https://toolradar.com/tools/tripo-ai/pricing)

**Rodin（Hyper3D）**
- 写実的な物や、密できれいな四角ポリゴンが欲しい場合に向く、と評される。「最終的な見せ場のアセット向け」と勧める検証者もいる — [Meshy compare: meshy-vs-rodin](https://www.meshy.ai/compare/meshy-vs-rodin)（Meshy の自社ページ）; [IndieHackers](https://www.indiehackers.com/post/best-ai-3d-model-generator-in-2026-i-tested-9-of-the-best-and-here-is-what-i-found-70ecab1a0a)
- 無料プランは「生成・プレビューは無料、ダウンロード時にクレジット消費」。登録時に10クレジットもらえるが、Gen-2 の高密度モデルは約40クレジットかかり足りないことがある。有料プランの価格は情報源によって違う（Education $12、Creator $24〜30、Business $120／月）— [costbench: Rodin](https://www.costbench.com/software/ai-3d-generation/rodin-hyper3d/); [costbench: Rodin free plan](https://www.costbench.com/software/ai-3d-generation/rodin-hyper3d/free-plan/)
- 書き出し形式は GLB／OBJ／FBX／STL／USDZ。Voxel スタイルのページがある — [Hyper3D: voxel style](https://hyper3d.ai/styles/voxel)

**Hunyuan3D（Tencent）**
- 2.1 は「新しいPBRモデル、VAEエンコーダ、学習コードまですべて公開」された — [arXiv: Hunyuan3D 2.1](https://arxiv.org/html/2506.15442v1); [GitHub Tencent/Hunyuan3D-2](https://github.com/Tencent/Hunyuan3D-2)
- 3.0（2025年9月）はクラウドサービスとして公開され、無料で使える。オープンソースとして公開されたのは別モデルの Hunyuan3D-Omni — [CGWORLD 2025-09](https://cgworld.jp/flashnews/01-202509-Hunyuan3D-30.html); [Pandaily](https://pandaily.com/tencent-unveils-hunyuan-3d-3-0-ai-model-tripling-modeling-accuracy-with-free-access)
- 3.1（2026年2月ごろ）は、Scenario や Runware などのホスティングサービス経由で提供されている。Scenario 上の 3.1 Pro には「Optimized Mesh」やポリゴンタイプの切り替えがない — [Scenario help: Hunyuan 3D](https://help.scenario.com/articles/5967392966-hunyuan-3d-models-the-essentials); [Runware docs](https://runware.ai/docs/models/tencent-hunyuan-3d-3-1-pro.md); [CGWORLD 2026-02](https://cgworld.jp/flashnews/01-202602-TencentHY3D.html)
- 海外向けにクラウド版「Hunyuan 3D Engine」を公開 — [Tencent](https://www.tencent.com/en-us/articles/2202235.html)

**TRELLIS.2（Microsoft）**
- 40億パラメータの Image-to-3D モデル。出力はPBRマテリアル付きのメッシュ（Base Color／Roughness／Metallic／Opacity）。NVIDIA の24GB以上のGPUが必要。GLB はデフォルトで OPAQUE（不透明）として書き出される — [Hugging Face microsoft/TRELLIS.2-4B](https://huggingface.co/microsoft/trellis.2-4b)

**Stable Fast 3D／SPAR3D（Stability AI）**
- 1枚の画像から高速に3D化するモデル。SPAR3D は点群を経由するので、生成後に形を編集できる — [Stability AI: SPAR3D](https://stability.ai/news/stable-point-aware-3d); [Stability AI: Stable Fast 3D](https://stability.ai/news/introducing-stable-fast-3d)（2024〜2025年初めの発表なので古い可能性あり）

**Sloyd／Kaedim／CSM／Luma Genie**
- Sloyd：ゲームアセット専門で、パラメータで形を調整するテンプレート型。無料〜約$50／月。商用利用とマーケットプレイスでの再販は Studio 以上 — [Sloyd blog（自社）](https://www.sloyd.ai/blog/ai-3d-model-generator-pricing); [costbench: Sloyd](https://costbench.com/software/ai-3d-generation/sloyd/)
- Kaedim：$50〜$1,200／月と高め。$50 はお試し扱いという記載もある — [costbench: Kaedim vs Sloyd](https://www.costbench.com/compare/kaedim-vs-sloyd/)
- CSM：Tinkerer（無料）、Maker（$20）、Creative Pro（$60） — [costbench: CSM vs Sloyd](https://www.costbench.com/compare/csm-vs-sloyd/)
- Luma Genie：価格の記載が情報源によって違う（$0〜100 または $30〜300）。Luma 全体のプランに含まれ、3D単体のプランはないという記述がある — [costbench: Luma Genie vs Sloyd](https://www.costbench.com/compare/luma-genie-vs-sloyd/)

### Inferences
- 今回のプロジェクトは「まる」様式の小物を何十個も作る想定。その場合、本命は Meshy（ローポリ化・Smart Topology・リメッシュ無料・Unity プラグイン）と Tripo（四角ポリゴン中心のトポロジ、Stylization）。Rodin は見せ場のガチョウ1体のような用途向け。
- 自分のPCで動かす選択肢（TRELLIS.2 は24GB GPU＋Linux推奨、Hunyuan3D 2.x）は、ユーザーのPCのGPUによっては現実的でない。クラウドの無料枠で試す方が手軽。
- まるい単純な形の小物は、AI生成でなくても、今使っている Blender の Python 自動生成（`build_props.py`）で十分作れる可能性がある。AIが特に役立つのは、ガチョウのような有機的な形のキャラだと考えられる。

### Gaps
- 「小さなデフォルメ小物」に絞った第三者の比較（同じ入力画像で出力を並べたもの）は見つからなかった。
- Tripo の公式料金ページは 403 で読めず、価格は第三者の情報のみ。
- Hunyuan3D 3.x のオープンソース化の状況、「HY3D 3.6」があるかどうかは確認できなかった。
- Sloyd／Kaedim／CSM／Luma の2026年の品質（デフォルメ小物）についての具体的な評価は見つからなかった。

## Q2. ライセンスと商用利用、日本での就活ポートフォリオでの注意

### Takeaway
有料プランなら、主要3つ（Meshy・Tripo・Rodin）はどれも商用利用できる。無料プランは CC BY 4.0（クレジット表記が必要）か、権利がサービス側に残る場合があり、条件がばらばら。オープンソースでは TRELLIS.2 が MIT で一番扱いやすい。Hunyuan3D は EU／英国／韓国が対象外だが、日本は対象地域に入る。就活では「どこにAIを使ったか」を具体的に開示し、人の手で直した部分を自分の成果として示すのが無難。

### Cited Findings
**Meshy**
- Free プランの出力は CC BY 4.0（クレジット表記すれば商用可）。有料プランは私的ライセンスで、商用利用に制限なし — [Meshy docs](https://docs.meshy.ai/en/webapp/pricing)
- 所有権の書き方が食い違っている。ドキュメントの表は Free でも「You own the output」としている。一方、料金ページは「所有できるのは有料プランのみ。Free は CC BY 4.0 を付与」としている — [Meshy docs](https://docs.meshy.ai/en/webapp/pricing); [Meshy pricing](https://meshy.ai/pricing)
- Free で作ったものを公開・販売するときは、説明文に Meshy のクレジットを書く必要がある。有料のときに作ったモデルは、後で Free に戻しても有料時の権利が残る — [Meshy Help: commercial use](https://intercom.help/meshy/en/articles/16102098-can-i-use-meshy-assets-commercially)

**Tripo**
- 有料プランはすべて商用利用できる。無料プランについては情報が食い違う。公式ドキュメントは「表記すれば商用可だが、IPは Tripo に属する」、利用規約5.2.1は「無料ユーザーの入力と出力の権利は Tripo が保持」、第三者は「無料は商用不可」としている — [Tripo help: commercial use](https://www.tripo3d.ai/help/privacy-policy/how-to-use-tripo-models-commercially); [Tripo blog](https://www.tripo3d.ai/blog/commercial-use-ai-3d-models); [Tripo game-dev license guide](https://www.tripo3d.ai/game-development/3d-assets-license-game-development)

**Rodin（Hyper3D）**
- 無料プランで商用利用できるかは情報源によって違う。公式の料金ページで商用ライセンスが明記されているのは Business プランだけ、という読み方がある（2026年10月時点の記事）— [costbench: Rodin free plan](https://www.costbench.com/software/ai-3d-generation/rodin-hyper3d/free-plan/); [hyper3d.ai/pricing](https://hyper3d.ai/pricing)

**Hunyuan3D**
- 2.0／2.1 のライセンスの対象地域は「EU、英国、韓国を除く全世界」。対象外の地域での使用は無許諾になる。月間アクティブユーザー（MAU）が100万人を超える場合は Tencent への連絡が必要 — [Hugging Face: Hunyuan3D-2 LICENSE](https://huggingface.co/tencent/Hunyuan3D-2/blob/main/LICENSE); [2.1 LICENSE mirror](https://gitserver.onethingai.com/ai-models/Hunyuan3D-2.1/raw/branch/main/LICENSE); [DeepWiki: license](https://deepwiki.com/Tencent/Hunyuan3D-2/9-license-and-terms)
- Omni も同じく EU／英国／韓国は対象外 — [DeepWiki: Hunyuan3D-Omni licensing](https://deepwiki.com/Tencent-Hunyuan/Hunyuan3D-Omni/6.1-licensing-and-legal)

**TRELLIS.2**
- モデルとコードは MIT ライセンス。ただし PBR テクスチャ処理で使う nvdiffrast／nvdiffrec は、それぞれ別のライセンス — [Hugging Face microsoft/TRELLIS.2-4B](https://huggingface.co/microsoft/trellis.2-4b)

**Stable Fast 3D／SPAR3D**
- Stability AI Community License。年間売上$1M未満の個人・組織なら商用無料、それ以上は Enterprise ライセンスが必要 — [Stability AI: SPAR3D](https://stability.ai/news/stable-point-aware-3d); [Stability AI license](https://stability.ai/license); [Hugging Face: stable-fast-3d](https://huggingface.co/stabilityai/stable-fast-3d)

**日本の就活・業界の受け止め方**
- 採用担当者からは「作品が本人の実力によるものか見分けにくい」という懸念が出ている — [ITmedia 小寺信良](https://www.itmedia.co.jp/news/article/2403/19/1240319176/3)（2024年の記事）
- CESA の調査では、ゲーム会社の生成AI利用で最も多いのは「人による確認・修正・監修」。企業が挙げる最大の課題は著作権・知的財産権 — [DIME](https://dime.jp/genre/2157293/)
- Steam ではストアページで生成AIの使用を開示する。2026年1月からは「開発効率化のためのAIツール」は開示不要になり、プレイヤーが目にするAI生成コンテンツだけ開示すればよくなった — [AUTOMATON 2026-08-14](https://automaton-media.com/articles/newsjp/20260814-460231/); [Game*Spark 2026-03-26](https://www.gamespark.jp/article/2026/03/26/164345.html)
- 欧米ではパブリッシャー契約に「生成AI使用禁止」の条項が急増している（カナダの弁護士 Haley MacLean 氏の証言。北米の案件に限った話）。Hooded Horse は「AIアセット一切禁止」 — [AUTOMATON](https://automaton-media.com/articles/newsjp/20260814-460231/)
- 欧米では生成AIへの反発が強い（『Clair Obscur: Expedition 33』がアワードの受賞を取り消された例）。日本は「忌避感はあるが欧米ほど強くない」 — [Game*Spark](https://www.gamespark.jp/article/2026/03/26/164345.html)
- Adobe Japan は、ゲーム業界の生成AIについて「どう受け止められるか」と透明性・信頼の問題を取り上げている — [Adobe Blog JP 2026-07-13](https://blog.adobe.com/jp/publish/2026/07/13/cc-firefly-game-dev-generative-ai-transparency-and-trust-final)
- 経済産業省は「コンテンツ制作のための生成AI利活用ガイドブック」を出している — [METI](https://www.meti.go.jp/policy/mono_info_service/contents/ai_houkokusyo_set.pdf)

### Inferences
- 日本在住なので Hunyuan3D の地域制限は直接は関係しない。ただし、ポートフォリオを海外（EU／英国）に向けて公開・配布する場合の扱いは、ライセンス上はっきりしない。法的に一番シンプルなのは TRELLIS.2（MIT）か、有料プランの Meshy／Tripo。
- 無料枠で作ったものは、CC BY のクレジット表記と、規約上の権利がどこにあるか（特に Tripo）に注意が必要。ポートフォリオ用に公開するなら、本番用のアセットは1か月だけ有料プランで作る、という選択肢がある。
- 就活で評価されるのは「AIで何を作ったか」より「エンジニアとして何を実装したか」と「AI出力をどう選び、直し、統一したか」だと考えられる。README／ポートフォリオに「アセット制作の工程：どの工程にどのツールを使い、どこを手で直したか」を書き、`docs/LEARNING.md` で説明できるようにしておくのが安全（これは推論で、企業ごとの方針は未確認）。
- ゲーム本体のコード・操作感・シェーダー／ライティングを自分で作っていれば、アセットにAIを使ってもエンジニア職の応募ではマイナスになりにくい、という見方もできる。ただし裏付けになる資料はない。

### Gaps
- 日本のゲーム会社がポートフォリオでの生成AI使用をどう評価するか、公式に書いた採用ページは見つからなかった（企業ごとに確認が必要）。
- Rodin の無料プランと Creator プランの商用条件は、公式の規約本文で確認できていない。

## Q3. よくある失敗と後処理、多くのアセットでスタイルを揃える方法

### Takeaway
AIの出力は「たたき台」と考える。よくある問題は、トポロジの乱れ、閉じていないジオメトリ、UVの乱れ、スケールがばらばら、ライティングが焼き込まれたテクスチャ、細部がつぶれる、など。スタイルを揃えるには「基準になる1枚の画像（スタイルガイド）から全部を Image-to-3D で作り、後でマテリアルを統一する」方法が繰り返し勧められている。ただし、その情報源の多くはツール会社自身。

### Cited Findings
- AIのそのままのメッシュは、トポロジの乱れ、閉じていない（非多様体）ジオメトリ、UVの乱れがよくある。最初にスケールを揃えるべき — [Tripo: indie game teams pipeline](https://www.tripo3d.ai/blog/explore/ai-3d-model-generator-for-indie-game-teams-pipeline)
- 書き出した時点で完成とみなさず、Blender で点検する（法線、スケール、ポリゴン数、UV、マテリアル）— [DEV: Image to 3D for Blender — what to check](https://dev.to/cannan_david/image-to-3d-for-blender-what-to-check-after-ai-generation-195k)
- リトポロジのときはシルエットと大きな形を保つ — [Tripo style guide](https://www.tripo3d.ai/game-development/style-guide-ai-3d-modeling-tools-for-game-assets)
- 基準になるスタイルガイド画像を1枚決め、全部をその画像から Image-to-3D で作り、後処理でマテリアルを統一する。成功したプロンプトは表に記録して再現できるようにする — [Tripo: consistent style prompt engineering](https://www.tripo3d.ai/blog/explore/prompt-engineering-for-consistent-style-across-models); [Tripo pipeline](https://www.tripo3d.ai/blog/explore/ai-3d-model-generator-for-indie-game-teams-pipeline)
- 「アートディレクションのずれ」（アセットを重ねるごとに少しずつスタイルがずれること）は、AIアセットが作り直しや廃棄になる最もよくある理由の1つ — [GamesMarket: consistency over volume](https://www.gamesmarket.global/consistency-over-volume-the-real-test-for-ai-generated-3d-assets-in-game-production/)
- ChatGPT の画像から一貫した3Dモデルを作る実践例がある — [DEV: Generating consistent 3D models from a ChatGPT image](https://dev.to/kojirovr/generating-consistent-3d-models-from-a-chatgpt-image-3hjg)
- Meshy には Smart Topology（四角ポリゴン化）、Remesh（0クレジット）、Low-Poly、AI Texturing（作り直し）があり、後処理の一部をツールの中でできる — [Meshy docs](https://docs.meshy.ai/en/webapp/pricing)
- TRELLIS.2 の出力はPBR（Roughness／Metallic）付きで、GLB は OPAQUE（不透明）で書き出される — [Hugging Face TRELLIS.2](https://huggingface.co/microsoft/trellis.2-4b)

### Inferences
- 今回の「まる」様式（単色に近い面、やわらかい陰影）では、AIのテクスチャをそのまま使うより、以下の流れが合うと考えられる。
  1. メッシュだけ使う（または Remesh／Decimate でポリゴンを減らす）
  2. Blender の Voxel Remesh → Smooth、または Shrinkwrap で表面を整える
  3. 頂点カラーか、少ない色のパレットテクスチャで塗り直す
  4. Unity の共通トゥーン／ランプシェーダーで陰影を揃える
  
  こうすれば、テクスチャに焼き込まれたライティングやノイズが消え、AIツールが違っても見た目を揃えやすい。
- スタイル統一のコツは2つ。(a) 3D化する前の「コンセプト画像の段階」で揃える（同じ画像AI・同じスタイル参照・同じ背景／ライティングの指示）。(b) 3D化した後は「マテリアルとシェーダーで揃える」。この2段階で考えるのがよい。

### Gaps
- Reddit（r/gamedev、r/blender）の具体的なスレッドは、今回の検索では見つからなかった。現場の生の声は不足している。
- デフォルメ小物（例：キノコ）での失敗例（左右対称の崩れ、裏側の推測ミスなど）を、画像付きで比較した記事は見つからなかった。

## Q4. おすすめのパイプライン（画像AIでコンセプト／三面図 → 3D化 → 後処理）と、インディーでの実例

### Takeaway
「画像AIで正面画や三面図を作る → Image-to-3D → Blender で直す」は2026年の定番の流れで、日本でも Nano Banana Pro → Hunyuan 3D Engine の実例が紹介されている。Steam では2026年のリリース作品の約30％が生成AIの使用を開示している。ただし、どの作品が3Dアセットに使ったかの内訳はない。GDC 2026 の調査では、アセット作成にAIを使うのは少数派。

### Cited Findings
- 実例：Google「Nano Banana Pro」で2D画像・三面図・表情差分を作り、Tencent「Hunyuan 3D Engine」で3Dモデル化する。Googleレンズで既存IPとデザインが似ていないか確認している — [Game*Spark 2026-03-26](https://www.gamespark.jp/article/2026/03/26/164345.html)
- Steam の開示によると、2025年リリース作品の約21％、2026年（1月末まで）のリリース作品の約30％が生成AIの使用を開示 — [Game*Spark](https://www.gamespark.jp/article/2026/03/26/164345.html)
- 2025年11月時点で、10,258タイトル（全体の約8％）がAI生成コンテンツの使用を開示（Totally Human Media の集計）— [AUTOMATON](https://automaton-media.com/articles/newsjp/20260814-460231/)
- GDC 2026 の調査（開発者3,000人以上）：個人の36％、会社の52％がAIを使用。主な用途はリサーチ、アイデア出し、日常業務で、アセット作成は少ない — [Game*Spark](https://www.gamespark.jp/article/2026/03/26/164345.html)
- Midjourney の画像から3D化する手順（Tripo の解説）— [Tripo: Midjourney image to 3D](https://www.tripo3d.ai/it/blog/midjourney-image-to-3d)
- インディー開発での Image-to-3D の位置づけ（ブロックアウト、背景の小物、プロトタイプ向き）— [TheXboxHub: image to 3D in indie production](https://www.thexboxhub.com/how-image-to-3d-tools-fit-into-indie-game-asset-production/)
- Meshy 公式の「ゲームで使える3Dモデルを作る」チュートリアル — [Meshy tutorial](https://www.meshy.ai/tutorials/generate-game-ready-3d-models)

### Inferences
- このプロジェクトに合う流れ（推論）：
  1. 画像AI（GPT image／Nano Banana／Midjourney／Flux のどれか1つに固定）で、`docs/ART_DIRECTION.md` の色パレットと形のルールを文章にしたプロンプトを使い、白背景・正面（必要なら三面図）の画像を作る
  2. Image-to-3D で作る（Meshy か Tripo。ガチョウは Rodin も試す）
  3. Blender 5.3 で、スケールと原点の調整、Remesh／Decimate、頂点カラーで塗り直し、FBX／GLB で書き出す。`build_props.py` と同じように Python で自動化できる部分は自動化する
  4. Unity の共通シェーダーで見た目を揃える
- オリジナリティ（CLAUDE.md の最重要ルール2）を守るため、画像の段階で既存IPに似ていないか確認する（Googleレンズで逆画像検索、上の実例と同じ）。この工程を記録に残すとよい。

### Gaps
- 「この流れで作ったデフォルメ3Dのインディー作品」を名前つきで特定した一次情報（開発者自身のポストモーテムなど）は見つからなかった。
- 画像AIごとの「三面図の一貫性」を比べたデータは見つからなかった。

## Q5. ボクセル（.vox）を出力できる、またはボクセルモードがあるツールはあるか

### Takeaway
主要ツールにあるのは「ボクセル風の見た目のメッシュを作る」モード（Tripo の Stylization > Voxel、Rodin の Voxel スタイル、Meshy のボクセルプリセット）で、.vox を直接書き出すものは確認できなかった。本物の .vox が必要なら、OBJ／GLB を MagicaVoxel などでボクセル化するのが一般的。Scenario や VoxAI が .vox を直接書き出せるという話は第三者の情報のみ。（なお、このプロジェクトはすでに「まる」様式に決めているので、ボクセルの優先度は低い。）

### Cited Findings
- Tripo の Stylization は、モデルを Lego／Voxel／Voronoi 風に変換する。Tripo の .vox 関連ページはファイル変換（VOX→OBJ／FBX など）で、生成機能ではない — [Tripo stylization](https://www.tripo3d.ai/features/ai-model-stylization); [Tripo: how to create voxel 3D models](https://www.tripo3d.ai/blog/how-to-create-voxel-3d-models); [Tripo VOX→OBJ converter](https://www.tripo3d.ai/3d-tools/convert/vox/to/obj)
- Hyper3D（Rodin）にはボクセルスタイルの生成ページがあるが、出力はポリゴンメッシュ（GLB／OBJ／FBX／STL／USDZ）。.vox が必要なら OBJ を MagicaVoxel でボクセル化することを勧めている — [Hyper3D voxel](https://hyper3d.ai/styles/voxel)
- Meshy にはボクセルのスタイルプリセットとローポリモードがある（第三者の情報）。.vox を直接書き出す機能は確認できない。Scenario は .VOX を直接書き出せる、VoxAI は AI で .vox を作れる、という話もある（どちらも第三者の主張で未検証）— [Rosebud: AI tool stack for voxel games 2026](https://lab.rosebud.ai/blog/ai-tool-stack-voxel-games-2026)

### Inferences
- 「まる」様式に決まっているので、ボクセル出力は今は必要ない。将来ボクセルの小物が必要になったら、メッシュを MagicaVoxel に取り込むか、Blender の Remesh（Blocks）でボクセル化すればよい。

### Gaps
- Scenario と VoxAI が .vox を直接書き出せるかは、公式ドキュメントで確認できていない。
