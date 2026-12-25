// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListSQLExecAuditLogRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the operation.</para>
        /// <remarks>
        /// <para>You can enter a fuzzy end time. The time format is YYYY-MM-DD hh:mm:ss. Keep the interval between the start time and the end time within one day to facilitate paginated retrieval and improve efficiency.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-11-08 11:00:00</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The execution status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>-1</b>: Execution failed.</description></item>
        /// <item><description><b>0</b>: Not executed.</description></item>
        /// <item><description><b>2</b>: Executing.</description></item>
        /// <item><description><b>-2</b>: Canceled.</description></item>
        /// <item><description><b>1</b>: Execution succeeded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExecState")]
        [Validation(Required=false)]
        public string ExecState { get; set; }

        /// <summary>
        /// <para>The nickname of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_OpUserName</para>
        /// </summary>
        [NameInMap("OpUserName")]
        [Validation(Required=false)]
        public string OpUserName { get; set; }

        /// <summary>
        /// <para>The starting page number. Enter a valid page number. If the page number exceeds the total number of pages, the total number of records may not be 0, but the operation audit log list may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The search name.</para>
        /// <remarks>
        /// <para>You can enter a database name as the search name. For instance-level SQL operations, you can enter an instance name.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test_SearchName</para>
        /// </summary>
        [NameInMap("SearchName")]
        [Validation(Required=false)]
        public string SearchName { get; set; }

        /// <summary>
        /// <para>The SQL type. Valid values for common SQL types:</para>
        /// <list type="bullet">
        /// <item><description><b>SELECT</b>: Query.</description></item>
        /// <item><description><b>INSERT</b>: Insert.</description></item>
        /// <item><description><b>DELETE</b>: Delete.</description></item>
        /// <item><description><b>CREATE_TABLE</b>: Create a table.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can view more SQL type values in <b>Operation Audit</b> &gt; <b>SQL Type</b> at the top of the console page.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT</para>
        /// </summary>
        [NameInMap("SqlType")]
        [Validation(Required=false)]
        public string SqlType { get; set; }

        /// <summary>
        /// <para>The start time of the operation.</para>
        /// <remarks>
        /// <para>You can enter a fuzzy start time. The time format is YYYY-MM-DD hh:mm:ss.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-11-08 11:04:00</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
