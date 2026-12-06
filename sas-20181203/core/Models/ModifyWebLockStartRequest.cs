// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyWebLockStartRequest : TeaModel {
        /// <summary>
        /// <para>The protection mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>block</b>: block</description></item>
        /// <item><description><b>audit</b>: alerting</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>block</para>
        /// </summary>
        [NameInMap("DefenceMode")]
        [Validation(Required=false)]
        public string DefenceMode { get; set; }

        /// <summary>
        /// <para>Specifies the protected directory. Separate multiple directories with commas (,).</para>
        /// <para>When the server stores the directory, a slash (/) is automatically appended to the end of the directory path. Use a path format with a trailing slash to avoid matching inconsistencies.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/home/admin/tomcat</para>
        /// </summary>
        [NameInMap("Dir")]
        [Validation(Required=false)]
        public string Dir { get; set; }

        /// <summary>
        /// <para>Specifies the directory addresses for which web tamper-proofing protection is not required, which are excluded directories.</para>
        /// <remarks>
        /// <para>If the protection mode <b>Mode</b> is set to <b>blacklist</b>, you must configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>/home/admin/java</para>
        /// </summary>
        [NameInMap("ExclusiveDir")]
        [Validation(Required=false)]
        public string ExclusiveDir { get; set; }

        /// <summary>
        /// <para>Specifies the files for which web tamper-proofing protection is not required, which are excluded files.</para>
        /// <remarks>
        /// <para>If the protection mode <b>Mode</b> is set to <b>blacklist</b>, you must configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>/home/admin/tomcat/localhost.log</para>
        /// </summary>
        [NameInMap("ExclusiveFile")]
        [Validation(Required=false)]
        public string ExclusiveFile { get; set; }

        /// <summary>
        /// <para>Specifies the file types for which web tamper-proofing protection is not required, which are excluded file types. Separate multiple file types with semicolons. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>php</description></item>
        /// <item><description>jsp</description></item>
        /// <item><description>asp</description></item>
        /// <item><description>aspx</description></item>
        /// <item><description>js</description></item>
        /// <item><description>cgi</description></item>
        /// <item><description>html</description></item>
        /// <item><description>htm</description></item>
        /// <item><description>xml</description></item>
        /// <item><description>shtml</description></item>
        /// <item><description>shtm</description></item>
        /// <item><description>jpg</description></item>
        /// <item><description>gif</description></item>
        /// <item><description>png</description></item>
        /// </list>
        /// <remarks>
        /// <para>If the protection mode <b>Mode</b> is set to <b>blacklist</b>, you must configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>jpg</para>
        /// </summary>
        [NameInMap("ExclusiveFileType")]
        [Validation(Required=false)]
        public string ExclusiveFileType { get; set; }

        /// <summary>
        /// <para>Specifies the file types that require web tamper-proofing protection. Separate multiple file types with semicolons. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>php</description></item>
        /// <item><description>jsp</description></item>
        /// <item><description>asp</description></item>
        /// <item><description>aspx</description></item>
        /// <item><description>js</description></item>
        /// <item><description>cgi</description></item>
        /// <item><description>html</description></item>
        /// <item><description>htm</description></item>
        /// <item><description>xml</description></item>
        /// <item><description>shtml</description></item>
        /// <item><description>shtm</description></item>
        /// <item><description>jpg</description></item>
        /// <item><description>gif</description></item>
        /// <item><description>png</description></item>
        /// </list>
        /// <remarks>
        /// <para>If the protection mode <b>Mode</b> is set to <b>whitelist</b>, you must configure this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>php</para>
        /// </summary>
        [NameInMap("InclusiveFileType")]
        [Validation(Required=false)]
        public string InclusiveFileType { get; set; }

        /// <summary>
        /// <para>Configures the local backup path to securely back up the protected directory.<br>The format of the protected directory address may differ between Linux and Windows servers. Make sure that you enter the correct format. You can refer to the following directory formats:</para>
        /// <list type="bullet">
        /// <item><description>Linux server: /usr/local/aegis/bak</description></item>
        /// <item><description>Windows server: C:\Program Files (x86)\Alibaba\Aegis\bak</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/usr/local/backup</para>
        /// </summary>
        [NameInMap("LocalBackupDir")]
        [Validation(Required=false)]
        public string LocalBackupDir { get; set; }

        /// <summary>
        /// <para>Specifies the protection type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>whitelist</b>: whitelist mode. Protects the added protected directories and file types.</description></item>
        /// <item><description><b>blacklist</b>: blacklist mode. Protects all non-excluded subdirectories, file types, and specified files under the added protected directory.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>whitelist</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>Specifies the UUID of the server to be protected.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80d2f7d6-31a9-4d7f-8ff4-7ecc42f89ca****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
