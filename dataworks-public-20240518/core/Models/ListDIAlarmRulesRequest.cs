// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListDIAlarmRulesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the specific alert rule to query. If you leave this parameter empty, all alert rules for the specified task are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>34988</para>
        /// </summary>
        [NameInMap("DIAlarmRuleId")]
        [Validation(Required=false)]
        public long? DIAlarmRuleId { get; set; }

        /// <summary>
        /// <para>The ID of the data integration task for which you want to query alert rules. This parameter is required. You can call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDIJobs">ListDIJobs</a> operation to query the target workspace and obtain the <c>Id</c> of the target task from <c>PagingInfo.DIJobs[]</c>.</para>
        /// <para>If <c>DI.Job.NotFound</c> is returned, use the same caller identity and region to call <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetDIJob">GetDIJob</a> with this task ID to query the details, and verify the workspace and access permissions of the target task. Both querying task details and querying alert rules by task ID verify the task version, source and destination channels, and synchronization type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000001</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public long? JobId { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
