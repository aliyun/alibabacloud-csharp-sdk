// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class GenerateSQLCatalogProfilesResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request. You can use the ID to troubleshoot issues. This is not the ID of an asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The asynchronous profile tasks for each template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;TemplateId&quot;:&quot;t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;TaskId&quot;:&quot;00000000-0000-0000-0000-000000000001&quot;,&quot;Status&quot;:&quot;READY&quot;}]</para>
        /// </summary>
        [NameInMap("Tasks")]
        [Validation(Required=false)]
        public List<GenerateSQLCatalogProfilesResponseBodyTasks> Tasks { get; set; }
        public class GenerateSQLCatalogProfilesResponseBodyTasks : TeaModel {
            /// <summary>
            /// <para>The status of the current object. For a profile task, READY indicates that the task is completed, while PENDING or PROCESSING indicates that the task is accepted or being executed. To check the data watermark status, you must also refer to CompleteThrough.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the asynchronous task. Use DescribeTaskInfo to query switch tasks. For profile tasks, read ProfileStatus and ProfileTaskId in the template details to retrieve the status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-0000-0000-000000000001</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The ID of the SQL template. The format is t2_ followed by 64 lowercase hexadecimal characters. You can obtain the ID from the template list of the current instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

        }

    }

}
