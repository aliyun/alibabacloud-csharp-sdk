// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListTaskInstanceOperationLogsRequest : TeaModel {
        /// <summary>
        /// <para>The date for which you want to query operation logs. Specify a UNIX timestamp in milliseconds. The query is performed on a daily basis. By default, the operation logs for the current day are queried. You can query operation logs from the past 31 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1710239005403</para>
        /// </summary>
        [NameInMap("Date")]
        [Validation(Required=false)]
        public long? Date { get; set; }

        /// <summary>
        /// <para>The ID of the task instance. You can obtain it from the <c>PagingInfo.TaskInstances[].Id</c> field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTaskInstances">ListTaskInstances</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
