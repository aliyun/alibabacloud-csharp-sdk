// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class MicroSandboxConfig : TeaModel {
        /// <summary>
        /// <para>The ID of the ACR Enterprise Edition image repository instance. It is used in pair with the MicroSandbox image. This parameter is optional. If it is not provided, the server resolves it on demand.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cri-xxxxxxxxxx</para>
        /// </summary>
        [NameInMap("acrInstanceId")]
        [Validation(Required=false)]
        public string AcrInstanceId { get; set; }

        /// <summary>
        /// <para>The image address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fc-e2b-registry.cn-hangzhou.cr.aliyuncs.com/runtime/base:v0.0.53</para>
        /// </summary>
        [NameInMap("image")]
        [Validation(Required=false)]
        public string Image { get; set; }

        /// <summary>
        /// <para>The operating system type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>linux-amd64</para>
        /// </summary>
        [NameInMap("osType")]
        [Validation(Required=false)]
        public string OsType { get; set; }

        /// <summary>
        /// <para>The ready command.</para>
        /// 
        /// <b>Example:</b>
        /// <para>curl -fs <a href="http://127.0.0.1:8080/health">http://127.0.0.1:8080/health</a></para>
        /// </summary>
        [NameInMap("readyCommand")]
        [Validation(Required=false)]
        public string ReadyCommand { get; set; }

        /// <summary>
        /// <para>The image repository configuration.</para>
        /// </summary>
        [NameInMap("registryConfig")]
        [Validation(Required=false)]
        public RegistryConfig RegistryConfig { get; set; }

        /// <summary>
        /// <para>The start command.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/usr/local/bin/start-service</para>
        /// </summary>
        [NameInMap("startCommand")]
        [Validation(Required=false)]
        public string StartCommand { get; set; }

        /// <summary>
        /// <para>The build steps.</para>
        /// </summary>
        [NameInMap("steps")]
        [Validation(Required=false)]
        public List<Step> Steps { get; set; }

    }

}
