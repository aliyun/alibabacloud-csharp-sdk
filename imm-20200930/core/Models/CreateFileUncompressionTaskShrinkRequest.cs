// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CreateFileUncompressionTaskShrinkRequest : TeaModel {
        /// <summary>
        /// <para><b>Leave this parameter empty unless otherwise required.</b></para>
        /// <para>The chain authorization configuration. This parameter is optional. For more information, see <a href="https://help.aliyun.com/document_detail/465340.html">Use chain authorization to access resources of other entities</a>.</para>
        /// </summary>
        [NameInMap("CredentialConfig")]
        [Validation(Required=false)]
        public string CredentialConfigShrink { get; set; }

        /// <summary>
        /// <para>The message notification configuration. For details, click Notification. For the format of asynchronous notification messages, see <a href="https://help.aliyun.com/document_detail/2743997.html">Asynchronous notification message format</a>.</para>
        /// <remarks>
        /// <para>Intelligent Media Management does not support specifying a callback URL for API callbacks. Use MNS.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public string NotificationShrink { get; set; }

        /// <summary>
        /// <para>The password of the encrypted archive.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The name of the project. For more information about how to obtain the project name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The list of files to extract. If this parameter is empty, the entire archive is extracted. Default value: empty.</para>
        /// </summary>
        [NameInMap("SelectedFiles")]
        [Validation(Required=false)]
        public string SelectedFilesShrink { get; set; }

        /// <summary>
        /// <para>The OSS URL of the archive.</para>
        /// <para>The OSS URL format is oss://${Bucket}/${Object}. <c>${Bucket}</c> is the name of the OSS bucket that resides in the same region as the current project. <c>${Object}</c> is the full path of compressed file, including compressed file name extension.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://test-bucket/test-object.zip</para>
        /// </summary>
        [NameInMap("SourceURI")]
        [Validation(Required=false)]
        public string SourceURI { get; set; }

        /// <summary>
        /// <para>The destination OSS URL for the extracted files. The selected files or the entire archive are extracted to this URL.</para>
        /// <para>The OSS URL format is oss://${Bucket}/${Object}. <c>${Bucket}</c> is the name of the OSS bucket that resides in the same region as the current project. <c>${Object}</c> is the full path of the file, including the file name extension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://test-bucket/test-dir/</para>
        /// </summary>
        [NameInMap("TargetURI")]
        [Validation(Required=false)]
        public string TargetURI { get; set; }

        /// <summary>
        /// <para>The custom user data. This data is returned in asynchronous message notifications to help you associate and process the notifications in your system. The maximum length is 2,048 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
