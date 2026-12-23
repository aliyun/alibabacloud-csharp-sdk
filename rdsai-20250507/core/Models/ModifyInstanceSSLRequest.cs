// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ModifyInstanceSSLRequest : TeaModel {
        /// <summary>
        /// <para>The reserved parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ra-branch-123456789012abcd</para>
        /// </summary>
        [NameInMap("BranchName")]
        [Validation(Required=false)]
        public string BranchName { get; set; }

        /// <summary>
        /// <para>The certificate type. Currently, only <b>custom</b> is supported, which indicates that a custom certificate is used.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>SSLEnabled</b> is set to <b>1</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("CAType")]
        [Validation(Required=false)]
        public string CAType { get; set; }

        /// <summary>
        /// <para>The instance ID of the AI application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ra-supabase-8moov5lxba****</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Specifies whether to start or shutdown SSL. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Start.</description></item>
        /// <item><description><b>0</b>: Shutdown.<remarks>
        /// <list type="bullet">
        /// <item><description>If the instance has a system domain name, SSL cannot be shutdown to ensure HTTPS services for the system domain name. If a custom certificate is currently in use, setting SSLEnabled to 0 triggers an automatic switchover to the system certificate (CAType changes to system, and the certificate content is no longer returned). If the system certificate is already in use, it remains unchanged. SSL is shutdown only when SSLEnabled is set to 0 for instances without a system domain name.</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SSLEnabled")]
        [Validation(Required=false)]
        public int? SSLEnabled { get; set; }

        /// <summary>
        /// <para>The content of the custom certificate.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>CAType</b> is set to <b>custom</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN CERTIFICATE-----MIID*****QqEP-----END CERTIFICATE-----</para>
        /// </summary>
        [NameInMap("ServerCert")]
        [Validation(Required=false)]
        public string ServerCert { get; set; }

        /// <summary>
        /// <para>The private key of the certificate.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>CAType</b> is set to <b>custom</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN PRIVATE KEY-----MIIE****ihfg==-----END PRIVATE KEY-----</para>
        /// </summary>
        [NameInMap("ServerKey")]
        [Validation(Required=false)]
        public string ServerKey { get; set; }

    }

}
