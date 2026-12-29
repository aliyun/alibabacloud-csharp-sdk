// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaRoomListShrinkRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("AccountNo")]
        [Validation(Required=false)]
        public long? AccountNo { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>T1</para>
        /// </summary>
        [NameInMap("availabilityToken")]
        [Validation(Required=false)]
        public string AvailabilityToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("cache")]
        [Validation(Required=false)]
        public bool? Cache { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-08-16</para>
        /// </summary>
        [NameInMap("checkInDate")]
        [Validation(Required=false)]
        public string CheckInDate { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-08-18</para>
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

        /// <summary>
        /// <b>Example:</b>
        /// <para>USD</para>
        /// </summary>
        [NameInMap("currency")]
        [Validation(Required=false)]
        public string Currency { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>en_US</para>
        /// </summary>
        [NameInMap("locale")]
        [Validation(Required=false)]
        public string Locale { get; set; }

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
        /// <b>Example:</b>
        /// <para>H001</para>
        /// </summary>
        [NameInMap("providerHotelId")]
        [Validation(Required=false)]
        public string ProviderHotelId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>R001</para>
        /// </summary>
        [NameInMap("providerHotelRoomId")]
        [Validation(Required=false)]
        public string ProviderHotelRoomId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;PAY_NOW&quot;]</para>
        /// </summary>
        [NameInMap("rateTypes")]
        [Validation(Required=false)]
        public string RateTypesShrink { get; set; }

    }

}
