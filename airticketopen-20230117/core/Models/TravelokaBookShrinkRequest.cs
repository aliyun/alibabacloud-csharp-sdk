// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaBookShrinkRequest : TeaModel {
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
        public string ChildrenAgesShrink { get; set; }

        [NameInMap("contact")]
        [Validation(Required=false)]
        public string ContactShrink { get; set; }

        [NameInMap("guests")]
        [Validation(Required=false)]
        public string GuestsShrink { get; set; }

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
        public string RoomSpecsShrink { get; set; }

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
