// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class FinishAttachmentsUploadTaskRequest : TeaModel {
        /// <summary>
        /// <para>The lowercase file extension without a leading dot. Keep this value consistent with the one used when creating the upload task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>md</para>
        /// </summary>
        [NameInMap("fileExtension")]
        [Validation(Required=false)]
        public string FileExtension { get; set; }

        /// <summary>
        /// <para>The original file name. Include the file extension.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>report.md</para>
        /// </summary>
        [NameInMap("sourceName")]
        [Validation(Required=false)]
        public string SourceName { get; set; }

        /// <summary>
        /// <para>The relative path of the file in the session workspace. Keep this value consistent with the workspacePath returned when creating the upload task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>source/att_12345678.md</para>
        /// </summary>
        [NameInMap("workspacePath")]
        [Validation(Required=false)]
        public string WorkspacePath { get; set; }

    }

}
