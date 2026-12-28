// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeWebLockConfigListResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of web tamper-proofing protection settings.</para>
        /// </summary>
        [NameInMap("ConfigList")]
        [Validation(Required=false)]
        public List<DescribeWebLockConfigListResponseBodyConfigList> ConfigList { get; set; }
        public class DescribeWebLockConfigListResponseBodyConfigList : TeaModel {
            /// <summary>
            /// <para>The protection pattern. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>block</b>: Block</description></item>
            /// <item><description><b>audit</b>: Alerting</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>audit</para>
            /// </summary>
            [NameInMap("DefenceMode")]
            [Validation(Required=false)]
            public string DefenceMode { get; set; }

            /// <summary>
            /// <para>The web tamper-proofing protected directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/www/tmp/</para>
            /// </summary>
            [NameInMap("Dir")]
            [Validation(Required=false)]
            public string Dir { get; set; }

            /// <summary>
            /// <para>The directories excluded from web tamper-proofing.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the protection pattern <b>Mode</b> is set to <b>blacklist</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>/home/admin/tomcat</para>
            /// </summary>
            [NameInMap("ExclusiveDir")]
            [Validation(Required=false)]
            public string ExclusiveDir { get; set; }

            /// <summary>
            /// <para>The files excluded from web tamper-proofing.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the protection pattern <b>Mode</b> is set to <b>blacklist</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>/home/admin/tomcat/localhost.log</para>
            /// </summary>
            [NameInMap("ExclusiveFile")]
            [Validation(Required=false)]
            public string ExclusiveFile { get; set; }

            /// <summary>
            /// <para>The file types excluded from web tamper-proofing.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the protection pattern <b>Mode</b> is set to <b>blacklist</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>*.jpg</para>
            /// </summary>
            [NameInMap("ExclusiveFileType")]
            [Validation(Required=false)]
            public string ExclusiveFileType { get; set; }

            /// <summary>
            /// <para>The ID of the protected directory configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The files protected by web tamper-proofing.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the protection pattern <b>Mode</b> is set to <b>whitelist</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>/home/admin/tomcat/aaa.log</para>
            /// </summary>
            [NameInMap("InclusiveFile")]
            [Validation(Required=false)]
            public string InclusiveFile { get; set; }

            /// <summary>
            /// <para>The file types protected by web tamper-proofing.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the protection pattern <b>Mode</b> is set to <b>whitelist</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>jpg</para>
            /// </summary>
            [NameInMap("InclusiveFileType")]
            [Validation(Required=false)]
            public string InclusiveFileType { get; set; }

            /// <summary>
            /// <para>The local backup path used to securely back up the protected directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/local/backup</para>
            /// </summary>
            [NameInMap("LocalBackupDir")]
            [Validation(Required=false)]
            public string LocalBackupDir { get; set; }

            /// <summary>
            /// <para>The web tamper-proofing protection pattern. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>whitelist</b>: whitelist mode. Protects the added protected directories and file types.</description></item>
            /// <item><description><b>blacklist</b>: blacklist mode. Protects all non-excluded subdirectories, file types, and specified files under the added protected directories.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>blacklist</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The UUID of the server protected by web tamper-proofing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80d2f7d6-31a9-4d7f-8ff4-7ecc42f8****</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier generated by Alibaba Cloud for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D9354C1A-D709-4873-9AAE-41513327B247</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of web tamper-proofing protected directories configured for the server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
