// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class RocketMQ : TeaModel {
        /// <summary>
        /// <para>The ID of the RocketMQ instance. This parameter is required if you use RocketMQ for message notifications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_11111111111_BYcNy2Nc</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the RocketMQ topic. This parameter is required if you use RocketMQ for message notifications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>topic1</para>
        /// </summary>
        [NameInMap("TopicName")]
        [Validation(Required=false)]
        public string TopicName { get; set; }

    }

}
