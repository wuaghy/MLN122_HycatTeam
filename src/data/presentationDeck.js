import {
  Blocks,
  Building2,
  Cpu,
  Database,
  Gamepad2,
  Landmark,
  Network,
  ShieldCheck,
  Sparkles,
  TrendingUp,
} from 'lucide-react'

export const navItems = [
  { id: 'hero', label: 'Mở đầu' },
  { id: 'theory', label: 'Cơ sở lý luận' },
  { id: 'monopoly-forms', label: 'Biểu hiện mới' },
  { id: 'state-monopoly', label: 'Độc quyền nhà nước' },
  { id: 'historical-role', label: 'Vai trò lịch sử' },
  { id: 'practical', label: 'Thực tiễn' },
  { id: 'closing', label: 'Kết luận' },
  { id: 'creative-product', label: 'Sản phẩm sáng tạo' },
]

export const heroTimeline = [
  'Cạnh tranh tự do',
  'Tích tụ tư bản',
  'Độc quyền',
  'Độc quyền nhà nước',
  'Kinh tế số',
]

export const heroHighlights = [
  {
    icon: TrendingUp,
    title: 'Quy luật vận động',
    text: 'Độc quyền là kết quả lịch sử của cạnh tranh, tích tụ và tập trung tư bản.',
  },
  {
    icon: Network,
    title: 'Hình thức mới',
    text: 'Ngày nay độc quyền biểu hiện qua nền tảng số, dữ liệu, cloud và hệ sinh thái.',
  },
  {
    icon: Landmark,
    title: 'Vai trò nhà nước',
    text: 'Nhà nước vừa điều tiết thị trường, vừa tham gia vào cấu trúc quyền lực kinh tế.',
  },
]

export const theoryData = [
  {
    id: 'theory-1',
    title: 'Bản chất và nguyên nhân hình thành độc quyền',
    lead:
      'Độc quyền không xuất hiện ngẫu nhiên. Nó là kết quả tất yếu của cạnh tranh gay gắt trong chủ nghĩa tư bản.',
    bullets: [
      'Cạnh tranh buộc doanh nghiệp phải đổi mới, mở rộng quy mô và tìm lợi nhuận siêu ngạch.',
      'Tích lũy, tích tụ và tập trung tư bản làm sức mạnh kinh tế dồn vào số ít doanh nghiệp lớn.',
      'Khi quy mô và thị phần vượt ngưỡng, các tổ chức độc quyền hình thành để chi phối thị trường.',
    ],
    more:
      'Về logic lịch sử, cạnh tranh tự do càng phát triển thì xu hướng tập trung sản xuất và tập trung tư bản càng mạnh. Quá trình này chuyển cạnh tranh từ nhiều doanh nghiệp nhỏ sang quyền lực của một số ít chủ thể chi phối giá cả, sản lượng và điều kiện thị trường.',
  },
  {
    id: 'theory-2',
    title: 'Chủ nghĩa tư bản độc quyền nhà nước',
    lead:
      'Khi độc quyền lớn lên, nhà nước không đứng ngoài mà dần tham gia điều tiết, hỗ trợ và hợp thức hóa quyền lực kinh tế.',
    bullets: [
      'Nhà nước dùng pháp luật, ngân sách và chính sách công để ổn định môi trường tích lũy.',
      'Nhiều ngành chiến lược gắn chặt với đầu tư công, cứu trợ, mua sắm công và hạ tầng.',
      'Quan hệ giữa tư bản độc quyền và nhà nước trở nên đan xen hơn trong khủng hoảng và cạnh tranh toàn cầu.',
    ],
    more:
      'Chủ nghĩa tư bản độc quyền nhà nước là sự kết hợp giữa sức mạnh của các tổ chức độc quyền và sức mạnh tổ chức của nhà nước tư sản. Điều này làm cho cạnh tranh không mất đi mà đổi hình thức, mở rộng sang đấu tranh về công nghệ, hạ tầng, dữ liệu và chuỗi cung ứng.',
  },
  {
    id: 'theory-3',
    title: 'Giá trị lý luận của V.I.\u00A0Lênin',
    lead:
      'Lý luận của Lênin giúp giải thích vì sao độc quyền là xu hướng tất yếu của chủ nghĩa tư bản hiện đại.',
    bullets: [
      'Giúp nhận diện cấu trúc quyền lực kinh tế vượt ra khỏi thị trường hàng hóa truyền thống.',
      'Làm rõ mối liên hệ giữa độc quyền, tài chính, nhà nước và xuất khẩu tư bản.',
      'Tạo cơ sở để nhìn các hiện tượng mới như Big Tech, nền tảng số và độc quyền dữ liệu.',
    ],
    more:
      'Giá trị lớn nhất của học thuyết là phương pháp luận: nhìn hiện tượng kinh tế như một quá trình vận động lịch sử, trong đó các hình thức độc quyền luôn biến đổi nhưng quy luật tích lũy, tập trung và chi phối vẫn còn nguyên.',
  },
]

export const monopolyFormsData = [
  {
    icon: Network,
    title: 'Độc quyền nền tảng số',
    summary:
      'Nền tảng giữ vai trò cổng vào thị trường, kiểm soát nơi người dùng gặp sản phẩm và dịch vụ.',
    bullets: ['Quyền định vị nội dung và lưu lượng', 'Khóa hệ sinh thái người dùng', 'Làm chủ hạ tầng tương tác'],
  },
  {
    icon: Database,
    title: 'Độc quyền dữ liệu lớn',
    summary:
      'Dữ liệu trở thành tài sản chiến lược, tạo lợi thế học máy, cá nhân hóa và dự báo hành vi.',
    bullets: ['Dữ liệu càng nhiều, mô hình càng mạnh', 'Rào cản gia nhập ngày càng cao', 'Tích lũy dữ liệu thay cho tích lũy hàng hóa'],
  },
  {
    icon: Cpu,
    title: 'Độc quyền công nghệ lõi',
    summary:
      'AI, chip, cloud, thuật toán và tiêu chuẩn kỹ thuật trở thành điểm then chốt của sức mạnh độc quyền.',
    bullets: ['Nắm công nghệ gốc', 'Chi phối chuỗi cung ứng', 'Quyết định tốc độ đổi mới'],
  },
  {
    icon: Building2,
    title: 'Vai trò công ty xuyên quốc gia',
    summary:
      'Các tập đoàn xuyên biên giới mở rộng quyền lực qua mua bán, liên minh và kiểm soát chuỗi giá trị.',
    bullets: ['Thâu tóm thị trường mới', 'Tối ưu lợi nhuận toàn cầu', 'Điều phối công nghệ và vốn'],
  },
]

export const stateMonopolyEssence = [
  "Bản chất: Sự kết hợp sức mạnh của các tổ chức độc quyền tư nhân với sức mạnh của nhà nước tư bản thành một thiết chế và thể chế thống nhất nhằm phục vụ lợi ích của các tổ chức độc quyền và cứu nguy cho chủ nghĩa tư bản.",
  "Nguyên nhân 1: Tích tụ và tập trung tư bản cao độ làm cơ cấu kinh tế lớn đòi hỏi một trung tâm điều tiết xã hội từ nhà nước.",
  "Nguyên nhân 2: Sự phát triển của phân công lao động xã hội làm xuất hiện các ngành mới cần vốn lớn mà tư nhân không thể làm (như hàng không vũ trụ, năng lượng, giao thông).",
  "Nguyên nhân 3: Sự thống trị của độc quyền làm gia tăng mâu thuẫn giai cấp, nhà nước phải can thiệp để xoa dịu.",
  "Nguyên nhân 4: Xu hướng quốc tế hóa kinh tế và cạnh tranh quốc tế gay gắt đòi hỏi nhà nước làm hậu thuẫn (hàng rào thuế quan, bảo hộ).",
]

export const stateMonopolyData = [
  {
    icon: ShieldCheck,
    title: 'Sự kết hợp về nhân sự',
    bullets: [
      'Sự đan xen nhân sự hai chiều: nhà tư bản làm quan chức và quan chức làm giám đốc (VD: Henry Paulson - cựu CEO Goldman Sachs làm Bộ trưởng Tài chính Mỹ).',
      'Lập các hội đồng tư vấn chính phủ với sự tham gia của các tỷ phú công nghệ (Big Tech) để định hình chính sách.',
      'Sử dụng các tổ chức vận động hành lang (Lobby) để thông qua luật có lợi cho tập đoàn độc quyền.',
    ],
  },
  {
    icon: Landmark,
    title: 'Hình thành và phát triển sở hữu nhà nước',
    bullets: [
      'Nhà nước xây dựng, mua lại các doanh nghiệp và dùng ngân sách để cứu trợ tư bản khi khủng hoảng.',
      'Ví dụ: Chương trình TARP (700 tỷ USD) của Mỹ cứu vãn các ngân hàng và tập đoàn bảo hiểm như AIG khỏi sụp đổ năm 2008.',
      'Các đạo luật trợ cấp khổng lồ cho ngành công nghiệp lõi (Ví dụ: Đạo luật CHIPS Act 2022 của Mỹ trợ cấp hàng chục tỷ USD cho các công ty bán dẫn như TSMC, Intel).',
    ],
  },
  {
    icon: Blocks,
    title: 'Sự điều tiết kinh tế của nhà nước',
    bullets: [
      'Ngân sách và thuế: Điều tiết bằng các chính sách ưu đãi thuế, tín dụng cho độc quyền.',
      'Mua sắm công: Nhà nước là khách hàng lớn nhất, tiêu thụ phần lớn sản phẩm (đặc biệt là vũ khí, công nghệ quốc phòng).',
      'Kế hoạch hóa vĩ mô: Dùng công cụ pháp luật để can thiệp, ổn định thị trường, bảo vệ quyền lợi của tư bản độc quyền trên trường quốc tế.',
    ],
  },
]

export const stateMonopolyVietnam = {
  title: 'Liên hệ tại Việt Nam',
  body: 'Việt Nam phát triển nền kinh tế thị trường định hướng xã hội chủ nghĩa. Kinh tế nhà nước giữ vai trò chủ đạo nhưng không phải là Độc quyền Nhà nước theo bản chất tư bản chủ nghĩa. Kinh tế nhà nước ở Việt Nam nhằm mục tiêu dân giàu, nước mạnh, công bằng, dân chủ, văn minh.',
}

export const historicalRolePositive = [
  'Thúc đẩy lực lượng sản xuất phát triển mạnh mẽ: Tạo ra bước nhảy vọt về năng suất lao động, Cách mạng Công nghiệp, ứng dụng KHCN.',
  'Xã hội hóa sản xuất: Chuyển nền sản xuất nhỏ lẻ thành nền sản xuất lớn hiện đại, kết nối các nền kinh tế thành hệ thống toàn cầu.',
  'Thiết lập kỷ luật lao động công nghiệp và nền dân chủ tư sản (tạo ra hệ thống pháp luật, nhà nước pháp quyền dù còn hạn chế).',
]

export const historicalRoleLimitations = [
  'Mục đích lợi nhuận: Chạy theo lợi nhuận tối đa, không phục vụ nhu cầu xã hội, dẫn đến sản xuất thừa và khủng hoảng chu kỳ.',
  'Bần cùng hóa người lao động: Khoảng cách giàu nghèo ngày càng lớn (Liên hệ: AI thay thế công việc, khiến một bộ phận mất việc làm).',
  'Phân hóa giàu nghèo toàn cầu: Bóc lột các nước đang phát triển (Liên hệ: Big Tech khai thác dữ liệu người dùng toàn cầu giá rẻ).',
  'Gây ra chiến tranh và xung đột: Cạnh tranh thị trường dẫn tới chiến tranh (Liên hệ: Chiến tranh thương mại, cạnh tranh địa chính trị công nghệ bán dẫn).',
  'Hủy hoại môi trường: Bóc lột tài nguyên thiên nhiên (Liên hệ: Các trung tâm dữ liệu AI tiêu thụ năng lượng và nước khổng lồ).',
]

export const historicalRoleConclusion = "Vai trò lịch sử của CNTB là tạo ra những tiền đề vật chất - kỹ thuật, kinh tế, xã hội cho sự ra đời của phương thức sản xuất cộng sản chủ nghĩa, nhưng đồng thời tạo ra những mâu thuẫn dẫn tới sự thay thế tất yếu của nó."

export const bigTechData = [
  {
    title: 'OpenAI',
    tag: 'Mô hình nền tảng AI',
    ecosystem: 'ChatGPT, API, model ecosystem, công cụ sinh nội dung và agent.',
    advantage: 'Lợi thế ở mô hình lõi, thương hiệu AI và tốc độ lan tỏa người dùng.',
    monopolyLink: 'Tập trung tư bản AI diễn ra qua mô hình, dữ liệu huấn luyện và quyền truy cập hệ sinh thái.',
  },
  {
    title: 'Microsoft AI',
    tag: 'Cloud + Enterprise',
    ecosystem: 'Azure, Copilot, GitHub, Office, tích hợp doanh nghiệp và hạ tầng cloud.',
    advantage: 'Nắm cloud enterprise, hệ sinh thái công việc và kênh phân phối doanh nghiệp.',
    monopolyLink: 'Độc quyền hạ tầng điện toán và tích hợp dọc làm tăng rào cản gia nhập.',
  },
  {
    title: 'Google AI',
    tag: 'Search + Data + Ads',
    ecosystem: 'Search, Gemini, Android, YouTube, quảng cáo và dữ liệu người dùng lớn.',
    advantage: 'Sở hữu dữ liệu hành vi, phân phối toàn cầu và tiêu chuẩn truy cập thông tin.',
    monopolyLink: 'Độc quyền dữ liệu và cổng vào thị trường thể hiện rõ trong nền tảng tìm kiếm và quảng cáo.',
  },
]

export const practicalTabs = [
  {
    id: 'capital',
    label: 'Tập trung tư bản',
    title: 'AI đòi hỏi vốn cực lớn',
    bullets: [
      'Huấn luyện mô hình cần hạ tầng, chip, điện năng và nhân lực chuyên sâu.',
      'Chỉ số ít doanh nghiệp đủ khả năng duy trì vòng đầu tư liên tục.',
    ],
  },
  {
    id: 'data',
    label: 'Độc quyền dữ liệu',
    title: 'Dữ liệu là nguồn lợi thế cạnh tranh',
    bullets: [
      'Dữ liệu người dùng, tương tác và hành vi tạo lợi thế huấn luyện và cá nhân hóa.',
      'Doanh nghiệp có dữ liệu lớn thường giữ vị thế thị trường cao hơn.',
    ],
  },
  {
    id: 'cloud',
    label: 'Hạ tầng cloud',
    title: 'Điện toán đám mây là cổng vào AI',
    bullets: [
      'Cloud quyết định khả năng mở rộng, tốc độ triển khai và chi phí vận hành.',
      'Ai kiểm soát hạ tầng sẽ kiểm soát nhịp phát triển hệ sinh thái.',
    ],
  },
  {
    id: 'ecosystem',
    label: 'Hệ sinh thái',
    title: 'Độc quyền qua liên kết chiến lược',
    bullets: [
      'Mua bán, đối tác và tích hợp chéo khóa người dùng trong một vòng tròn dịch vụ.',
      'Giá trị không nằm riêng ở sản phẩm mà ở hệ sinh thái bao quanh nó.',
    ],
  },
  {
    id: 'strategy',
    label: 'Liên kết chiến lược',
    title: 'Liên minh làm tăng sức mạnh độc quyền',
    bullets: [
      'Các quan hệ đầu tư, mua lại hoặc ký kết độc quyền làm thị trường càng tập trung.',
      'Từ góc nhìn Mác - Lênin, đây là hình thức mới của tập trung và chi phối tư bản.',
    ],
  },
]

export const conclusionData = [
  {
    title: 'Độc quyền tư bản & ĐQNN',
    body:
      'Độc quyền là hệ quả tất yếu của cạnh tranh tự do. Sự kết hợp giữa độc quyền và sức mạnh nhà nước (ĐQNN) nhằm cứu vãn CNTB nhưng không giải quyết được mâu thuẫn cơ bản.',
  },
  {
    title: 'Vai trò & Hạn chế của CNTB',
    body:
      'CNTB có công lớn trong việc phát triển lực lượng sản xuất và xã hội hóa toàn cầu, nhưng mang bản chất bóc lột và tạo ra bất bình đẳng sâu sắc.',
  },
  {
    title: 'Tính quy luật',
    body:
      'Những mâu thuẫn nội tại của CNTB tất yếu dẫn đến sự vận động khách quan để thay thế bằng một phương thức sản xuất mới tiến bộ hơn.',
  },
]

export const creativeProductData = {
  eyebrow: 'Sản phẩm sáng tạo',
  title: 'The Last Shop',
  subtitle: 'Mô phỏng quá trình cạnh tranh tự do dẫn đến độc quyền.',
  description:
    'Người chơi nhập vai doanh nghiệp, ra quyết định về giá, sản xuất, đổi mới công nghệ và mở rộng thị phần. Qua nhiều vòng, thị trường xuất hiện xu hướng tích tụ, tập trung và hình thành độc quyền.',
  cards: [
    {
      icon: Gamepad2,
      title: 'Nhập vai doanh nghiệp',
      body: 'Mỗi người chơi đại diện cho một chủ thể cạnh tranh trên thị trường.',
    },
    {
      icon: TrendingUp,
      title: 'Ra quyết định chiến lược',
      body: 'Lựa chọn đầu tư, giảm giá, đổi mới công nghệ hoặc mở rộng sản xuất.',
    },
    {
      icon: Sparkles,
      title: 'Quan sát độc quyền hình thành',
      body: 'Kết quả mô phỏng cho thấy cạnh tranh có thể dẫn tới tích tụ và tập trung tư bản.',
    },
  ],
  downloads: [
    {
      id: 'windows',
      label: 'Tải Windows',
      href: '/downloads/TheLastShop-Windows.zip',
      enabled: false,
      message: 'Bản tải Windows đang được cập nhật.',
    },
    {
      id: 'android',
      label: 'Tải Android',
      href: '/downloads/TheLastShop-Android.apk',
      enabled: false,
      message: 'Bản tải Android đang được cập nhật.',
    },
  ],
  previewImage: '/game-preview/the-last-shop-background.png',
}

export const qaData = {
  quickQuestions: [
    'Bản chất của Độc quyền Nhà nước là gì?',
    'Thành tựu và hạn chế của CNTB?',
    'Big Tech AI liên hệ với độc quyền thế nào?',
    'Độc quyền nhà nước khác gì độc quyền tư bản?',
  ],
  conclusionItems: [
    {
      title: 'Hỏi đáp học thuật',
      body: 'Dùng để trao đổi nhanh về các nội dung trong bài thuyết trình và mở rộng câu hỏi học thuật.',
    },
    {
      title: 'Phản biện',
      body: 'Có thể hỏi theo hướng so sánh, chứng minh, hoặc liên hệ thực tiễn để dùng khi trình bày.',
    },
    {
      title: 'Liên hệ thực tế',
      body: 'Trợ lý sẽ ưu tiên trả lời theo góc nhìn Mác - Lênin, kinh tế chính trị và thực tiễn thị trường hiện nay.',
    },
  ],
  welcomeMessage:
    'Xin chào, mình là trợ lý học thuật của bài thuyết trình. Bạn có thể hỏi về độc quyền, độc quyền nhà nước, Big Tech AI, nền tảng số, dữ liệu lớn, công nghệ lõi hoặc cách phản biện khi thuyết trình.',
}
