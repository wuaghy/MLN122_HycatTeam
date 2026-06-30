using System.Collections.Generic;

namespace TheLastShop.Data
{
    public static class RoundDatabase
    {
        public const int TotalRounds = 7;

        public static RoundData GetRound(int roundNumber)
        {
            return roundNumber switch
            {
                1 => CreateRoundOne(),
                2 => CreateRoundTwo(),
                3 => CreateRoundThree(),
                4 => CreateRoundFour(),
                5 => CreateRoundFive(),
                6 => CreateRoundSix(),
                7 => CreateRoundSeven(),
                _ => null
            };
        }

        private static RoundData CreateRoundOne()
        {
            return new RoundData(
                1,
                "Vòng 1 – Thị trường cạnh tranh",
                "Bạn vừa mở một tiệm tạp hóa nhỏ trong khu phố. Xung quanh có nhiều cửa hàng cùng cạnh tranh. Người dân có nhiều lựa chọn mua sắm. Bạn cần chọn chiến lược đầu tiên để thu hút khách. Bạn sẽ làm gì?",
                "Assets/Sprites/RoundImage/round1_market.png",
                "Đang cập nhật",
                "Nội dung lý thuyết Round 1 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData(
                        "A",
                        "Giảm giá nhẹ",
                        "Khách hàng tăng nhanh, nhưng lợi nhuận của cửa hàng giảm nhẹ. Đây là cách cạnh tranh phổ biến trong thị trường.",
                        -10,
                        15,
                        0,
                        0,
                        0),
                    new ChoiceData(
                        "B",
                        "Giữ giá ổn định, tăng chất lượng phục vụ",
                        "Cửa hàng tăng trưởng chậm nhưng ổn định. Khách hàng bắt đầu tin tưởng cửa hàng của bạn hơn.",
                        5,
                        10,
                        5,
                        0,
                        0),
                    new ChoiceData(
                        "C",
                        "Nhập hàng chất lượng cao",
                        "Bạn tốn thêm chi phí nhập hàng, nhưng cửa hàng có hình ảnh tốt hơn trong mắt khách hàng.",
                        -15,
                        20,
                        5,
                        0,
                        0),
                    new ChoiceData(
                        "D",
                        "Tăng giá để kiếm lời nhanh",
                        "Bạn có thêm tiền ngay, nhưng một phần khách hàng chuyển sang cửa hàng khác vì họ còn nhiều lựa chọn.",
                        15,
                        -15,
                        0,
                        0,
                        0)
                });
        }

        private static RoundData CreateRoundTwo()
        {
            return new RoundData(
                2,
                "Vòng 2 – MegaMart xuất hiện",
                "MegaMart vừa khai trương và bán hàng rẻ hơn thị trường 30%. Nhiều khách hàng bắt đầu chuyển sang MegaMart. Cửa hàng của bạn đứng trước áp lực cạnh tranh lớn. Bạn sẽ làm gì?",
                "Assets/Sprites/RoundImage/round2_megamart_appears.png",
                "Cạnh tranh dẫn đến phân hóa",
                "Nội dung lý thuyết Round 2 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData("A", "Giảm giá theo MegaMart", "Bạn giữ được một phần khách hàng, nhưng cửa hàng nhỏ khó có thể chịu lỗ lâu như một tập đoàn lớn.", -25, 15, 0, -5, 10),
                    new ChoiceData("B", "Không giảm giá, giữ khách quen", "Bạn giữ được bản sắc của cửa hàng, nhưng một phần khách hàng vẫn chuyển sang MegaMart vì giá rẻ.", 5, -10, 5, -5, 10),
                    new ChoiceData("C", "Vay tiền để cạnh tranh", "Bạn có thêm vốn ngắn hạn, nhưng bắt đầu chịu áp lực nợ. Cửa hàng phụ thuộc nhiều hơn vào nguồn vốn bên ngoài.", 20, 10, -10, -5, 10),
                    new ChoiceData("D", "Hợp tác với cửa hàng nhỏ khác", "Liên kết giúp các cửa hàng nhỏ có thêm sức mạnh trước áp lực của tập đoàn lớn.", -5, 5, 10, 10, 5)
                });
        }

        private static RoundData CreateRoundThree()
        {
            return new RoundData(
                3,
                "Vòng 3 – Nhà cung cấp bị khóa",
                "Nhà cung cấp chính trong khu phố đã ký hợp đồng ưu tiên với MegaMart. Cửa hàng nhỏ không còn nhập được hàng với giá tốt như trước. Bạn cần tìm cách duy trì nguồn hàng. Bạn sẽ làm gì?",
                "Assets/Sprites/RoundImage/round3_supplier_locked.png",
                "Kiểm soát nguồn cung",
                "Nội dung lý thuyết Round 3 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData("A", "Tìm nhà cung cấp xa hơn", "Bạn tốn thêm chi phí, nhưng vẫn giữ được sự độc lập về nguồn hàng.", -15, -5, 10, 5, 5),
                    new ChoiceData("B", "Mua hàng lại từ MegaMart", "Cửa hàng vẫn có hàng để bán, nhưng bắt đầu phụ thuộc trực tiếp vào MegaMart.", -10, 5, -25, -15, 20),
                    new ChoiceData("C", "Tăng giá bán để bù chi phí", "Bạn có thêm tiền ngắn hạn, nhưng khách hàng không hài lòng vì giá tăng.", 10, -20, 0, -5, 10),
                    new ChoiceData("D", "Cùng các cửa hàng nhỏ nhập hàng chung", "Liên kết nhập hàng giúp các cửa hàng nhỏ có sức thương lượng tốt hơn.", -10, 5, 15, 15, 5)
                });
        }

        private static RoundData CreateRoundFour()
        {
            return new RoundData(
                4,
                "Vòng 4 – Cửa hàng nhỏ biến mất",
                "Sau nhiều vòng cạnh tranh, một số cửa hàng nhỏ đã đóng cửa. MegaMart đề nghị mua lại cửa hàng của bạn hoặc biến cửa hàng thành điểm bán phụ thuộc. Bạn sẽ chọn hướng nào?",
                "Assets/Sprites/RoundImage/round4_shops_closing.png",
                "Tập trung tư bản",
                "Nội dung lý thuyết Round 4 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData("A", "Bán cửa hàng cho MegaMart", "Bạn có tiền ngay, nhưng cửa hàng không còn độc lập. Thị trường mất thêm một đối thủ nhỏ.", 40, -30, -100, -25, 30),
                    new ChoiceData("B", "Từ chối và tiếp tục tự kinh doanh", "Bạn giữ được sự độc lập, nhưng áp lực cạnh tranh ngày càng lớn.", -10, -5, 15, -10, 15),
                    new ChoiceData("C", "Trở thành đại lý của MegaMart", "Cửa hàng sống sót, nhưng bạn mất dần quyền tự chủ trong nguồn hàng và giá bán.", 20, 10, -40, -20, 25),
                    new ChoiceData("D", "Lập liên minh cửa hàng nhỏ", "Các cửa hàng nhỏ có thêm cơ hội tồn tại nếu cùng hợp tác.", -15, 10, 20, 20, 5)
                });
        }

        private static RoundData CreateRoundFive()
        {
            return new RoundData(
                5,
                "Vòng 5 – Giá rẻ đã kết thúc",
                "MegaMart bắt đầu tăng giá sau khi nhiều cửa hàng nhỏ đóng cửa. Người dân không còn nhiều lựa chọn mua sắm. Cửa hàng của bạn nên làm gì?",
                "Assets/Sprites/RoundImage/round5_price_increase.png",
                "Giá độc quyền",
                "Nội dung lý thuyết Round 5 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData("A", "Giữ giá hợp lý để kéo khách trở lại", "Khách hàng bắt đầu quay lại, nhưng cửa hàng chịu áp lực tài chính.", -15, 20, 10, 10, -5),
                    new ChoiceData("B", "Tăng giá theo MegaMart", "Bạn kiếm được nhiều tiền hơn, nhưng người tiêu dùng tiếp tục chịu thiệt.", 25, -20, 0, -10, 10),
                    new ChoiceData("C", "Chạy chiến dịch ủng hộ cửa hàng địa phương", "Cộng đồng bắt đầu nhận ra tác động của độc quyền và quay lại ủng hộ cửa hàng địa phương.", -10, 20, 15, 15, -5),
                    new ChoiceData("D", "Xin làm nhà phân phối phụ cho MegaMart", "Bạn sống sót về tài chính, nhưng cửa hàng ngày càng phụ thuộc vào MegaMart.", 20, 10, -30, -20, 25)
                });
        }

        private static RoundData CreateRoundSix()
        {
            return new RoundData(
                6,
                "Vòng 6 – Nhà nước can thiệp",
                "Thị trường khu phố đang mất cân bằng. MegaMart có ảnh hưởng ngày càng lớn đến giá cả, nguồn hàng và người tiêu dùng. Nhà nước cần lựa chọn biện pháp nào để bảo vệ cạnh tranh và lợi ích xã hội?",
                "Assets/Sprites/RoundImage/round6_state_intervention.png",
                "Vai trò điều tiết của nhà nước",
                "Nội dung lý thuyết Round 6 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData("A", "Không can thiệp, để thị trường tự điều chỉnh", "MegaMart tiếp tục mở rộng. Cạnh tranh suy giảm nghiêm trọng.", 0, -10, -10, -25, 25),
                    new ChoiceData("B", "Kiểm soát hợp đồng độc quyền nguồn cung", "Các cửa hàng nhỏ có cơ hội tiếp cận nguồn hàng công bằng hơn.", 5, 5, 15, 20, -15),
                    new ChoiceData("C", "Hỗ trợ cửa hàng nhỏ và hợp tác xã", "Cửa hàng nhỏ có thêm năng lực cạnh tranh và thị trường cân bằng hơn.", 20, 10, 20, 25, -10),
                    new ChoiceData("D", "Bình ổn giá mặt hàng thiết yếu", "Người tiêu dùng được bảo vệ tốt hơn, nhưng vẫn cần thêm biện pháp để duy trì cạnh tranh lâu dài.", 5, 15, 5, 10, -10)
                });
        }

        private static RoundData CreateRoundSeven()
        {
            return new RoundData(
                7,
                "Vòng 7 – Quyết định cuối cùng",
                "Sau nhiều biến động, cửa hàng của bạn đứng trước lựa chọn cuối cùng. Bạn muốn phát triển theo hướng nào để vừa tồn tại, vừa giữ được môi trường cạnh tranh lành mạnh?",
                "Assets/Sprites/RoundImage/round7_final_market.png",
                "Từ cạnh tranh đến độc quyền",
                "Nội dung lý thuyết Round 7 sẽ được bổ sung sau.",
                "Nguồn sẽ được bổ sung sau.",
                new List<ChoiceData>
                {
                    new ChoiceData("A", "Tối đa hóa lợi nhuận cá nhân", "Bạn có lợi ích ngắn hạn, nhưng không góp phần cải thiện môi trường cạnh tranh.", 20, -15, 0, -10, 10),
                    new ChoiceData("B", "Chấp nhận làm đại lý lâu dài cho MegaMart", "Cửa hàng tồn tại, nhưng mất quyền tự chủ và làm sức mạnh của MegaMart tăng lên.", 25, 10, -35, -20, 25),
                    new ChoiceData("C", "Liên minh cửa hàng nhỏ và giữ thị trường địa phương", "Các cửa hàng nhỏ có thêm cơ hội tồn tại, thị trường trở nên cân bằng hơn.", -10, 15, 20, 20, -15),
                    new ChoiceData("D", "Kiến nghị chính quyền tăng giám sát cạnh tranh", "Vai trò điều tiết của nhà nước giúp hạn chế độc quyền và bảo vệ lợi ích chung.", -5, 10, 15, 25, -20)
                });
        }
    }
}
