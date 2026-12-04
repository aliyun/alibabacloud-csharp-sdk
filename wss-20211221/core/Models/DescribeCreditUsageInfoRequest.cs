// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wss20211221.Models
{
    public class DescribeCreditUsageInfoRequest : TeaModel {
        /// <summary>
        /// <para>The business type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BUSINESS</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>The JSON string of the instance ID list. This parameter can be omitted when <c>UsageType=User</c>. Pass the credit package instance ID when <c>UsageType=CreditPackage</c>, and pass the <c>AgentId</c> when <c>UsageType=Agent</c>.</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public List<string> InstanceIds { get; set; }

        /// <summary>
        /// <para>The scenarios for operator usage. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NaturalMonthlyOwn or not specified: Natural monthly exclusive.</description></item>
        /// <item><description>JzYearlyShare: Jz annual shared.</description></item>
        /// <item><description>JzYearlyOwn: Jz annual exclusive.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>JzYearlyShare</para>
        /// </summary>
        [NameInMap("SceneType")]
        [Validation(Required=false)]
        public string SceneType { get; set; }

        /// <summary>
        /// <para>The usage type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>User: Returns the used amount, remaining amount, and consumption trend of the user&quot;s currently active credit packages.</description></item>
        /// <item><description>CreditPackage: Requires CreditPackageId. Returns the total amount and remaining amount of the specified credit package.</description></item>
        /// <item><description>Agent: Requires AgentId. Returns the cumulative credit usage, cumulative allocated quota, and the percentage of both.</description></item>
        /// <item><description>EndUser: Requires the Wuying ID. Returns the shared credit usage, pay-as-you-go credit usage, and total credit usage for the current period of the Wuying user.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>User</para>
        /// </summary>
        [NameInMap("UsageType")]
        [Validation(Required=false)]
        public string UsageType { get; set; }

    }

}
