// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class ReversedRegisterServerRequest : TeaModel {
        /// <summary>
        /// <para>The agent version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3.7.3</para>
        /// </summary>
        [NameInMap("AgentVersion")]
        [Validation(Required=false)]
        public string AgentVersion { get; set; }

        /// <summary>
        /// <para>The boot mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bios</para>
        /// </summary>
        [NameInMap("BootMode")]
        [Validation(Required=false)]
        public string BootMode { get; set; }

        /// <summary>
        /// <para>The number of CPU cores.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("Cpu")]
        [Validation(Required=false)]
        public int? Cpu { get; set; }

        /// <summary>
        /// <para>The disk information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;/dev/vda&quot;,&quot;boot&quot;:true,&quot;size&quot;:21474836480}]</para>
        /// </summary>
        [NameInMap("Disks")]
        [Validation(Required=false)]
        public string Disks { get; set; }

        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-0004ka624vrxrkwvnerl</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The hostname.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Hostname")]
        [Validation(Required=false)]
        public string Hostname { get; set; }

        /// <summary>
        /// <para>The internal IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("IpAddress")]
        [Validation(Required=false)]
        public string IpAddress { get; set; }

        /// <summary>
        /// <para>The memory size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4294967295</para>
        /// </summary>
        [NameInMap("Memory")]
        [Validation(Required=false)]
        public long? Memory { get; set; }

        /// <summary>
        /// <para>The operating system details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CentOS;7.8.2003</para>
        /// </summary>
        [NameInMap("OsDetail")]
        [Validation(Required=false)]
        public string OsDetail { get; set; }

        /// <summary>
        /// <para>The operating system type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>linux</para>
        /// </summary>
        [NameInMap("OsType")]
        [Validation(Required=false)]
        public string OsType { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The ID of the protected server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-000ikcyl8ucxtxl5f7pi</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

        /// <summary>
        /// <para>The UID of the Alibaba Cloud account to which the protected instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("UserUid")]
        [Validation(Required=false)]
        public long? UserUid { get; set; }

        /// <summary>
        /// <para>The data volume information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;capacity&quot;:21473787904,&quot;fsType&quot;:&quot;ext4&quot;,&quot;label&quot;:&quot;&quot;,&quot;used&quot;:-1}]</para>
        /// </summary>
        [NameInMap("Volumes")]
        [Validation(Required=false)]
        public string Volumes { get; set; }

    }

}
