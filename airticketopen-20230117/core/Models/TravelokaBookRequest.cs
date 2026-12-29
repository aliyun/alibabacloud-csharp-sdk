// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaBookRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-11-01</para>
        /// </summary>
        [NameInMap("checkInDate")]
        [Validation(Required=false)]
        public string CheckInDate { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-11-03</para>
        /// </summary>
        [NameInMap("checkOutDate")]
        [Validation(Required=false)]
        public string CheckOutDate { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[8]</para>
        /// </summary>
        [NameInMap("childrenAges")]
        [Validation(Required=false)]
        public List<int?> ChildrenAges { get; set; }

        [NameInMap("contact")]
        [Validation(Required=false)]
        public TravelokaBookRequestContact Contact { get; set; }
        public class TravelokaBookRequestContact : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para><a href="mailto:john@example.com">john@example.com</a></para>
            /// </summary>
            [NameInMap("email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>John</para>
            /// </summary>
            [NameInMap("firstName")]
            [Validation(Required=false)]
            public string FirstName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Doe</para>
            /// </summary>
            [NameInMap("lastName")]
            [Validation(Required=false)]
            public string LastName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>MR</para>
            /// </summary>
            [NameInMap("personTitle")]
            [Validation(Required=false)]
            public string PersonTitle { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;+628123456789&quot;]</para>
            /// </summary>
            [NameInMap("phone")]
            [Validation(Required=false)]
            public List<string> Phone { get; set; }

        }

        [NameInMap("guests")]
        [Validation(Required=false)]
        public List<TravelokaBookRequestGuests> Guests { get; set; }
        public class TravelokaBookRequestGuests : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Jane</para>
            /// </summary>
            [NameInMap("firstName")]
            [Validation(Required=false)]
            public string FirstName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Doe</para>
            /// </summary>
            [NameInMap("lastName")]
            [Validation(Required=false)]
            public string LastName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>MR</para>
            /// </summary>
            [NameInMap("title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("numAdults")]
        [Validation(Required=false)]
        public int? NumAdults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("numChildren")]
        [Validation(Required=false)]
        public int? NumChildren { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("numRooms")]
        [Validation(Required=false)]
        public int? NumRooms { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>H001</para>
        /// </summary>
        [NameInMap("providerHotelId")]
        [Validation(Required=false)]
        public string ProviderHotelId { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("roomSpecs")]
        [Validation(Required=false)]
        public List<TravelokaBookRequestRoomSpecs> RoomSpecs { get; set; }
        public class TravelokaBookRequestRoomSpecs : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4b1c2b99-be21-4a08-882a-e8b01a944af8</para>
            /// </summary>
            [NameInMap("availabilityToken")]
            [Validation(Required=false)]
            public string AvailabilityToken { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("breakfastIncluded")]
            [Validation(Required=false)]
            public bool? BreakfastIncluded { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>R001</para>
            /// </summary>
            [NameInMap("providerHotelRoomId")]
            [Validation(Required=false)]
            public string ProviderHotelRoomId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("refundable")]
            [Validation(Required=false)]
            public bool? Refundable { get; set; }

            [NameInMap("sellingRate")]
            [Validation(Required=false)]
            public TravelokaBookRequestRoomSpecsSellingRate SellingRate { get; set; }
            public class TravelokaBookRequestRoomSpecsSellingRate : TeaModel {
                [NameInMap("TracerId")]
                [Validation(Required=false)]
                public string TracerId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>USD</para>
                /// </summary>
                [NameInMap("currency")]
                [Validation(Required=false)]
                public string Currency { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("fees")]
                [Validation(Required=false)]
                public double? Fees { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("taxes")]
                [Validation(Required=false)]
                public double? Taxes { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>100.00</para>
                /// </summary>
                [NameInMap("totalFare")]
                [Validation(Required=false)]
                public double? TotalFare { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("wifiIncluded")]
            [Validation(Required=false)]
            public bool? WifiIncluded { get; set; }

        }

        [NameInMap("specialRequest")]
        [Validation(Required=false)]
        public string SpecialRequest { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>U1</para>
        /// </summary>
        [NameInMap("uniqueId")]
        [Validation(Required=false)]
        public string UniqueId { get; set; }

    }

}
