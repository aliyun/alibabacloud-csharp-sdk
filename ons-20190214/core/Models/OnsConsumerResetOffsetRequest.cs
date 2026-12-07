// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsConsumerResetOffsetRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the consumer group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GID_test_consumer_id</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The ID of the instance to which the group ID to be queried belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_111111111111_DOxxxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The timestamp to which the consumption offset is reset. This parameter takes effect only when <b>Type</b> is set to <b>1</b>. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1591153871000</para>
        /// </summary>
        [NameInMap("ResetTimestamp")]
        [Validation(Required=false)]
        public long? ResetTimestamp { get; set; }

        /// <summary>
        /// <para>The topic for which the consumption offset is reset.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-mq-topic</para>
        /// </summary>
        [NameInMap("Topic")]
        [Validation(Required=false)]
        public string Topic { get; set; }

        /// <summary>
        /// <para>The message clearing type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: clears all messages. When the consumer group consumes messages under this topic, it skips all currently accumulated (unconsumed) messages and starts consuming from the latest message sent after this point.</description></item>
        /// </list>
        /// <para> This clearing method is invalid for messages for which the program returns &quot;reconsumeLater&quot;, that is, messages that go through the retry process.</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: clears messages to a specified time. Specify a point in time. Only messages sent after this point in time are consumed.</description></item>
        /// </list>
        /// <para> The start and end times in the optional time range are respectively the production time of the earliest and latest messages stored in the topic. You cannot select a point in time beyond the optional time range.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public int? Type { get; set; }

    }

}
