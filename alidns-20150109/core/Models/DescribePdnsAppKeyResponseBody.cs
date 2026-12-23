// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsAppKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the Public DNS AppKey.</para>
        /// </summary>
        [NameInMap("AppKey")]
        [Validation(Required=false)]
        public DescribePdnsAppKeyResponseBodyAppKey AppKey { get; set; }
        public class DescribePdnsAppKeyResponseBodyAppKey : TeaModel {
            /// <summary>
            /// <para>The ID of the Public DNS AppKey.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456_789012</para>
            /// </summary>
            [NameInMap("AppKeyId")]
            [Validation(Required=false)]
            public string AppKeyId { get; set; }

            /// <summary>
            /// <para>The AppKey secret used to call Public DNS. Keep it secure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789ab****0123456789abcdef</para>
            /// </summary>
            [NameInMap("AppKeySecret")]
            [Validation(Required=false)]
            public string AppKeySecret { get; set; }

            /// <summary>
            /// <para>The time when the AppKey was created. The time is in UTC+8 and formatted as yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-14 08:00:00</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The timestamp of when the AppKey was created, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1527690629357</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The remark specified when the AppKey was created or modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test remark</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The status of the AppKey. Valid values: OPENED: Enabled. CLOSED: Disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OPENED</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-AA5CC38C5382</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
