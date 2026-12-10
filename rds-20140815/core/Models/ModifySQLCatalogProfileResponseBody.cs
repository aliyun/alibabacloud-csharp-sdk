// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class ModifySQLCatalogProfileResponseBody : TeaModel {
        /// <summary>
        /// <para>The current version of the profile and user edits. When you modify the profile, set ExpectedProfileVersion to the most recently read version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ProfileVersion")]
        [Validation(Required=false)]
        public long? ProfileVersion { get; set; }

        /// <summary>
        /// <para>The request ID, used for troubleshooting. This is not an asynchronous task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the current object. For a profile task, READY indicates that the task is complete, whereas PENDING or PROCESSING indicates that the task is accepted or being executed. For the data watermark status, you must check it together with CompleteThrough.</para>
        /// 
        /// <b>Example:</b>
        /// <para>READY</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The asynchronous task identifier. Use DescribeTaskInfo to query switch tasks. For profile tasks, read the result back by using ProfileStatus and ProfileTaskId in the template details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The SQL template identifier, in the format of t2_ followed by 64 lowercase hexadecimal characters. You can obtain this identifier from the template list of the current instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

    }

}
