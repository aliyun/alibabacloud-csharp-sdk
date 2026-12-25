// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class KnowledgeJobInfoVO : TeaModel {
        /// <summary>
        /// <para>The creation time of the task. The format is yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:00:00</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The creator of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample user</para>
        /// </summary>
        [NameInMap("Creator")]
        [Validation(Required=false)]
        public string Creator { get; set; }

        /// <summary>
        /// <para>The description of the task provided when the task is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Inventory the business knowledge of the order database</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The end time of the task. The format is yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:30:00</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The ID of the knowledge inventory task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public int? JobId { get; set; }

        /// <summary>
        /// <para>The number of knowledge items inventoried in the task, which is the sum of the counts of all knowledge types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("KnowledgeCnt")]
        [Validation(Required=false)]
        public int? KnowledgeCnt { get; set; }

        /// <summary>
        /// <para>The execution progress of the task, in percentage. It is calculated as the average progress of all subtasks. If there are no subtasks, the value is 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Progress")]
        [Validation(Required=false)]
        public int? Progress { get; set; }

        /// <summary>
        /// <para>The task number for display. If the task ID is less than 1000, it is padded to four digits. For example, if the task ID is 1, TASK_0001 is displayed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TASK_0001</para>
        /// </summary>
        [NameInMap("ShowJobId")]
        [Validation(Required=false)]
        public string ShowJobId { get; set; }

        /// <summary>
        /// <para>The status of the knowledge inventory task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>INIT: The task is created.</description></item>
        /// <item><description>RUNNING: The task is running.</description></item>
        /// <item><description>INTERCEPT: The task is interrupted.</description></item>
        /// <item><description>FAILED: The task failed.</description></item>
        /// <item><description>OVER: The task is terminated.</description></item>
        /// <item><description>SUCCESS: The task succeeded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The supplementary information provided when the task is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Focus on sorting out the relationship between order and payment data</para>
        /// </summary>
        [NameInMap("Supplement")]
        [Validation(Required=false)]
        public string Supplement { get; set; }

        /// <summary>
        /// <para>The number of tables involved in the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TableCnt")]
        [Validation(Required=false)]
        public int? TableCnt { get; set; }

    }

}
