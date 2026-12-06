// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class DescribeCommonLogFieldsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of log fields.</para>
        /// </summary>
        [NameInMap("LogFieldList")]
        [Validation(Required=false)]
        public List<DescribeCommonLogFieldsResponseBodyLogFieldList> LogFieldList { get; set; }
        public class DescribeCommonLogFieldsResponseBodyLogFieldList : TeaModel {
            /// <summary>
            /// <para>Indicates whether the log field is a default field.</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The log field is a default field.</description></item>
            /// <item><description><b>false</b>: The log field is not a default field.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsDefault")]
            [Validation(Required=false)]
            public bool? IsDefault { get; set; }

            /// <summary>
            /// <para>Specifies whether the log field is required.</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The log field is required.</description></item>
            /// <item><description><b>false</b>: The log field is not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsRequired")]
            [Validation(Required=false)]
            public bool? IsRequired { get; set; }

            /// <summary>
            /// <para>The log field.</para>
            /// <remarks>
            /// <para>For more information about the meanings of specific log fields, see the <b>WAF official documentation</b> (<a href="https://www.alibabacloud.com/help/en/waf/web-application-firewall-3-0/user-guide/fields-in-logs"><b>Log field descriptions</b></a>).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>final_action</para>
            /// </summary>
            [NameInMap("LogKey")]
            [Validation(Required=false)]
            public string LogKey { get; set; }

            /// <summary>
            /// <para>The status of the log field. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: offline.</description></item>
            /// <item><description><b>1</b>: online or in use.</description></item>
            /// <item><description><b>2</b>: pending offline.</description></item>
            /// <item><description><b>3</b>: pending online.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LogKeyStatus")]
            [Validation(Required=false)]
            public int? LogKeyStatus { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The status of the log field. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: offline.</description></item>
            /// <item><description><b>1</b>: online or in use.</description></item>
            /// <item><description><b>2</b>: pending offline.</description></item>
            /// <item><description><b>3</b>: pending online.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            [Obsolete]
            public bool? Status { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AB0775EB-2594-598A-97E1-51B1*******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of log fields.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
