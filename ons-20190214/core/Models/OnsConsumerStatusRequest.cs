// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsConsumerStatusRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to query detailed information. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: Queries detailed information. You can obtain the <b>ConsumerConnectionInfoList</b> and <b>DetailInTopicList</b> response parameters.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: Does not query detailed information. The <b>ConsumerConnectionInfoList</b> and <b>DetailInTopicList</b> response parameters are empty. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Detail")]
        [Validation(Required=false)]
        public bool? Detail { get; set; }

        /// <summary>
        /// <para>The ID of the consumer group to query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GID_test_group_id</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The instance ID corresponding to the group ID to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_111111111111_DOxxxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to print Jstack information. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: Prints Jstack information. You can obtain the stack information from the <b>Jstack</b> response parameter.</para>
        /// <remarks>
        /// <para>To print Jstack information, make sure that the <b>Detail</b> request parameter is set to <b>true</b>.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para><b>false</b>: Does not print Jstack information. The <b>Jstack</b> response parameter is empty. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NeedJstack")]
        [Validation(Required=false)]
        public bool? NeedJstack { get; set; }

    }

}
