// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaBookingSummaryRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>T1</para>
        /// </summary>
        [NameInMap("availabilityToken")]
        [Validation(Required=false)]
        public string AvailabilityToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>BT1</para>
        /// </summary>
        [NameInMap("bookingToken")]
        [Validation(Required=false)]
        public string BookingToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>ON123456</para>
        /// </summary>
        [NameInMap("issuanceId")]
        [Validation(Required=false)]
        public string IssuanceId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>U1</para>
        /// </summary>
        [NameInMap("uniqueId")]
        [Validation(Required=false)]
        public string UniqueId { get; set; }

    }

}
