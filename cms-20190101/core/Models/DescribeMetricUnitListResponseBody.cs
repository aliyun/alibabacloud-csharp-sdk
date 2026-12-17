// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeMetricUnitListResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>131DD9C8-9A32-4428-AD2E-4E3013B6E3A7</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public List<DescribeMetricUnitListResponseBodyResult> Result { get; set; }
        public class DescribeMetricUnitListResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The conversion relationships supported by the current metric unit. The key is the name of the target unit, and the value is the numerical conversion factor. Divide the value in the current unit by this factor to obtain the value in the target unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;s&quot;:1.0,&quot;minute&quot;:60.0}</para>
            /// </summary>
            [NameInMap("Conversions")]
            [Validation(Required=false)]
            public Dictionary<string, object> Conversions { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public DescribeMetricUnitListResponseBodyResultDescription Description { get; set; }
            public class DescribeMetricUnitListResponseBodyResultDescription : TeaModel {
                /// <summary>
                /// <para>The Chinese description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>秒</para>
                /// </summary>
                [NameInMap("Cn")]
                [Validation(Required=false)]
                public string Cn { get; set; }

                /// <summary>
                /// <para>The Chinese display name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>是</para>
                /// </summary>
                [NameInMap("DisplayNameCn")]
                [Validation(Required=false)]
                public string DisplayNameCn { get; set; }

                /// <summary>
                /// <para>The English description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>second</para>
                /// </summary>
                [NameInMap("En")]
                [Validation(Required=false)]
                public string En { get; set; }

            }

            /// <summary>
            /// <para>The name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Name</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the operation is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Successful.</description></item>
        /// <item><description>false: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
