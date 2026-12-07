// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsDLQMessagePageQueryByGroupIdRequest : TeaModel {
        /// <summary>
        /// <para>The start timestamp of the query range. Unit: milliseconds.
        /// When you retrieve subsequent messages by using <b>TaskId</b>, the value of this parameter does not take effect. The start time specified in the first query is used by default.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1570723200000</para>
        /// </summary>
        [NameInMap("BeginTime")]
        [Validation(Required=false)]
        public long? BeginTime { get; set; }

        /// <summary>
        /// <para>The current page number of messages to retrieve. The value starts from 1 and increments. The maximum value is 50. The page number cannot exceed the maximum number of pages when you retrieve messages.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The end timestamp of the query range. Unit: milliseconds.
        /// When you retrieve subsequent messages by using <b>TaskId</b>, the value of this parameter does not take effect. The end time specified in the first query is used by default.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1570809600000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The ID of the consumer group to be queried.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GID_test_group_id</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The instance ID corresponding to the messages to be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_111111111111_DOxxxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The maximum number of messages to display per page during paging. Default value: 20. Minimum value: 5. Maximum value: 50.
        /// When you retrieve subsequent messages by using <b>TaskId</b>, the settings of this parameter do not take effect. The number of messages per page specified in the first query is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the query task. This parameter is not required for the first query but is required for retrieving subsequent messages. You can obtain this field from the result of the previous query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0BC1310300002A9F000021E4D7A48346</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
