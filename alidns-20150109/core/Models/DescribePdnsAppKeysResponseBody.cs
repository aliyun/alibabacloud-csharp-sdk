// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsAppKeysResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of Public DNS AppKeys.</para>
        /// </summary>
        [NameInMap("AppKeys")]
        [Validation(Required=false)]
        public List<DescribePdnsAppKeysResponseBodyAppKeys> AppKeys { get; set; }
        public class DescribePdnsAppKeysResponseBodyAppKeys : TeaModel {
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
            /// <para>The list of edge DNS clusters bound to the AppKey.</para>
            /// </summary>
            [NameInMap("BindEdgeDnsClusters")]
            [Validation(Required=false)]
            public List<DescribePdnsAppKeysResponseBodyAppKeysBindEdgeDnsClusters> BindEdgeDnsClusters { get; set; }
            public class DescribePdnsAppKeysResponseBodyAppKeysBindEdgeDnsClusters : TeaModel {
                /// <summary>
                /// <para>The ID of the edge DNS cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cluster1</para>
                /// </summary>
                [NameInMap("ClusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The name of the edge DNS cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dns-cluster-example</para>
                /// </summary>
                [NameInMap("ClusterName")]
                [Validation(Required=false)]
                public string ClusterName { get; set; }

                /// <summary>
                /// <para>The ID of the user to which the edge DNS cluster belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ClusterUserId")]
                [Validation(Required=false)]
                public string ClusterUserId { get; set; }

            }

            /// <summary>
            /// <para>The time when the AppKey was created. The time is displayed in UTC+8 in the yyyy-MM-dd HH:mm:ss format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-14 08:00:00</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The time when the AppKey was created, represented as a timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1527690629357</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The remark entered when the AppKey was created or modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test remark</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The status of the AppKey. Valid values: OPENED: enabled. CLOSED: disabled.</para>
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
