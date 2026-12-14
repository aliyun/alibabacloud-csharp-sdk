// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class ModifySQLCatalogProfileResponseBody : TeaModel {
        /// <summary>
        /// <para>The current version of the profile and user edits. When modifying, use the recently read version as ExpectedProfileVersion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ProfileVersion")]
        [Validation(Required=false)]
        public long? ProfileVersion { get; set; }

        /// <summary>
        /// <para>The ID of the request, which is used for troubleshooting. This is not an asynchronous task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the current object. For profile tasks, READY indicates completion, while PENDING or PROCESSING only indicates that the task is accepted or being executed. The data watermark status must be evaluated together with CompleteThrough.</para>
        /// 
        /// <b>Example:</b>
        /// <para>READY</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the asynchronous task. Use DescribeTaskInfo to query switch tasks. For profile tasks, read the status back through ProfileStatus and ProfileTaskId in the template details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The ID of the SQL template. The format is t2_ followed by 64 lowercase hexadecimal characters. You can obtain it from the template list of the current instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
