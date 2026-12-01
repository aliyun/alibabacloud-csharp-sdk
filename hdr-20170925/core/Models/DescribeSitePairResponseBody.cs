// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeSitePairResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1637293095</para>
        /// </summary>
        [NameInMap("CreatedTime")]
        [Validation(Required=false)]
        public long? CreatedTime { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The primary site ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>si-0001jntih0phb0i2w1ya</para>
        /// </summary>
        [NameInMap("PrimarySiteId")]
        [Validation(Required=false)]
        public string PrimarySiteId { get; set; }

        /// <summary>
        /// <para>The primary site name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou Zone F</para>
        /// </summary>
        [NameInMap("PrimarySiteName")]
        [Validation(Required=false)]
        public string PrimarySiteName { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>700F1972-16A2-5639-A937-D2A6D61557B8</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The secondary site ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>si-0007rvzart0a2wpup82m</para>
        /// </summary>
        [NameInMap("SecondarySiteId")]
        [Validation(Required=false)]
        public string SecondarySiteId { get; set; }

        /// <summary>
        /// <para>The secondary site name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou Zone D</para>
        /// </summary>
        [NameInMap("SecondarySiteName")]
        [Validation(Required=false)]
        public string SecondarySiteName { get; set; }

        /// <summary>
        /// <para>The site pair ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-000j6lhiuvdqakqa6k7l</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

        /// <summary>
        /// <para>The site pair type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud2cloud</para>
        /// </summary>
        [NameInMap("SitePairType")]
        [Validation(Required=false)]
        public string SitePairType { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The version number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3.7.3</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
