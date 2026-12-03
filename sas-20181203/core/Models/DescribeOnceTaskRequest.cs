// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeOnceTaskRequest : TeaModel {
        /// <summary>
        /// <para>The number of the page to return. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The timestamp when the root task ended. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1651766520000</para>
        /// </summary>
        [NameInMap("EndTimeQuery")]
        [Validation(Required=false)]
        public long? EndTimeQuery { get; set; }

        /// <summary>
        /// <para>The number of client tasks per page in a paged query. Default value: <b>20</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>176618589410****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The root task ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeOnceTask~~">DescribeOnceTask</a> operation and specify TaskType to query the root task list. Obtain this parameter from TaskManageResponseList[].TaskId in the response.
        /// You must specify at least one of <b>TaskType</b> and <b>RootTaskId</b>. If neither is specified, the API returns an HTTP 400 error with the error code -101.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>bb5d657479bba5e1d308b6c9e85c9174</para>
        /// </summary>
        [NameInMap("RootTaskId")]
        [Validation(Required=false)]
        public string RootTaskId { get; set; }

        /// <summary>
        /// <para>The source of the task. Valid values include but are not limited to:</para>
        /// <list type="bullet">
        /// <item><description><b>schedule</b>: automatic scheduling for vulnerability scanning</description></item>
        /// <item><description><b>console</b>: one-click detection in the vulnerability scanning console</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>console</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The timestamp when the root task started. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1651737301000</para>
        /// </summary>
        [NameInMap("StartTimeQuery")]
        [Validation(Required=false)]
        public long? StartTimeQuery { get; set; }

        /// <summary>
        /// <para>The task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d7b2acf8d362742123e4a84e1bf8****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The task type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>VUL_CHECK_TASK</b>: vulnerability scanning task</description></item>
        /// <item><description><b>CLIENT_PROBLEM_CHECK</b>: client task</description></item>
        /// <item><description><b>CLIENT_DEV_OPS</b>: cloud O&amp;M task</description></item>
        /// <item><description><b>ASSET_SECURITY_CHECK</b>: asset collection task</description></item>
        /// <item><description><b>ASSET_REFRESH_HOST</b>: host asset synchronization task<remarks>
        /// <para>You must specify at least one of <b>TaskType</b> and <b>RootTaskId</b>. If neither is specified, the API returns an HTTP 400 error with the error code -101.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CLIENT_PROBLEM_CHECK</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
