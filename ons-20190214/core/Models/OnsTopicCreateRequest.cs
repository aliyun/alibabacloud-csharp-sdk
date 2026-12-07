// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsTopicCreateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the instance where the topic resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_188077086902****_BXSuW61e</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The message type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: Normal message</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: Partitionally ordered message</para>
        /// </description></item>
        /// <item><description><para><b>4</b>: Transactional message</para>
        /// </description></item>
        /// <item><description><para><b>5</b>: Scheduled and delayed message</para>
        /// </description></item>
        /// </list>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/155952.html">Message types</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("MessageType")]
        [Validation(Required=false)]
        public int? MessageType { get; set; }

        /// <summary>
        /// <para>The description of the topic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>测试</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The name of the topic to create. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description><para>The name must be 3 to 64 characters long. It can contain only letters, digits, hyphens (-), and underscores (_).</para>
        /// </description></item>
        /// <item><description><para>The name cannot start with CID or GID. These prefixes are reserved for group IDs.</para>
        /// </description></item>
        /// <item><description><para>If the instance has a namespace, the topic name must be unique within the instance. The name cannot match an existing topic name or group ID in the same instance. However, topic names can be reused across different instances. For example, a topic in instance A can have the same name as a topic in instance B.</para>
        /// </description></item>
        /// <item><description><para>If the instance does not have a namespace, the topic name must be globally unique across all instances and regions. The name cannot match any existing topic name or group ID.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>To check if an instance has a namespace, go to the <b>Instance Details</b> page in the ApsaraMQ for RocketMQ console. The information is in the <b>Basic Information</b> section.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
