// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListEnabledExtensionsForProjectRequest : TeaModel {
        /// <summary>
        /// <para>The extension point event code. You can obtain it from Extension.BindEventList returned by GetExtension, or see <a href="https://www.alibabacloud.com/help/en/dataworks/user-guide/formats-of-event-messages-sent-to-eventbridge">Extension point event codes</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>commit-file</para>
        /// </summary>
        [NameInMap("EventCode")]
        [Validation(Required=false)]
        public string EventCode { get; set; }

        /// <summary>
        /// <para>The code type of the file, passed as a string. For example, pass 10 for an ODPS SQL node. If specified, the system filters the extensions based on the file type rules configured for the event. If not specified, file type filtering is skipped. For valid values, see <a href="https://www.alibabacloud.com/help/en/dataworks/user-guide/dataworks-nodes">Node types</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("FileType")]
        [Validation(Required=false)]
        public string FileType { get; set; }

        /// <summary>
        /// <para>The ID of the target workspace. The value must be a positive integer. You can view it in the workspace list in the DataWorks console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
