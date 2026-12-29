// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaHotelOperationV2ShrinkRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;ID&quot;,&quot;CN&quot;]</para>
        /// </summary>
        [NameInMap("countryISOs")]
        [Validation(Required=false)]
        public string CountryISOsShrink { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;property&quot;,&quot;rooms&quot;]</para>
        /// </summary>
        [NameInMap("fields")]
        [Validation(Required=false)]
        public string FieldsShrink { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-10-19T00:00:00.000Z</para>
        /// </summary>
        [NameInMap("lastUpdateTime")]
        [Validation(Required=false)]
        public string LastUpdateTime { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>en_US</para>
        /// </summary>
        [NameInMap("locale")]
        [Validation(Required=false)]
        public string Locale { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;H001&quot;,&quot;H002&quot;]</para>
        /// </summary>
        [NameInMap("providerHotelIds")]
        [Validation(Required=false)]
        public string ProviderHotelIdsShrink { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public string To { get; set; }

    }

}
