// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The list of applications for container tamper-proofing.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ContainerWebDefenseApplicationDTOS")]
        [Validation(Required=false)]
        public List<OperateApplicationRequestContainerWebDefenseApplicationDTOS> ContainerWebDefenseApplicationDTOS { get; set; }
        public class OperateApplicationRequestContainerWebDefenseApplicationDTOS : TeaModel {
            /// <summary>
            /// <para>The ID of the container cluster to query.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeGroupedContainerInstances~~">DescribeGroupedContainerInstances</a> operation to obtain this parameter.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ceb68cc58234141828677e383bd21ff0c</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The configuration identifier of the application. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>add</b>: Applies to the asset.</description></item>
            /// <item><description><b>del</b>: Does not apply to the asset.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>add</para>
            /// </summary>
            [NameInMap("Flag")]
            [Validation(Required=false)]
            public string Flag { get; set; }

            /// <summary>
            /// <para>The unique identifier of the application. This parameter is not required when you add an application.</para>
            /// 
            /// <b>Example:</b>
            /// <para>196</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The tag value of the application.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>app:app-003</para>
            /// </summary>
            [NameInMap("Tag")]
            [Validation(Required=false)]
            public string Tag { get; set; }

        }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud accounts).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The rule ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300566</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

    }

}
