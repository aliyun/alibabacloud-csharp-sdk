// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210220.Models
{
    public class FindIdpListByLoginIdentifierRequest : TeaModel {
        /// <summary>
        /// <para>The features supported by the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Business&quot;:&quot;1&quot;}</para>
        /// </summary>
        [NameInMap("AvailableFeatures")]
        [Validation(Required=false)]
        public Dictionary<string, string> AvailableFeatures { get; set; }

        /// <summary>
        /// <para>The custom client identifier used to distinguish different applications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc</para>
        /// </summary>
        [NameInMap("ClientChannel")]
        [Validation(Required=false)]
        public string ClientChannel { get; set; }

        /// <summary>
        /// <para>The custom unique ID of the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>370b56f8-2812-4b6c-bfa6-2560791c****</para>
        /// </summary>
        [NameInMap("ClientId")]
        [Validation(Required=false)]
        public string ClientId { get; set; }

        /// <summary>
        /// <para>The IP address of the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22.21.XX.XX</para>
        /// </summary>
        [NameInMap("ClientIp")]
        [Validation(Required=false)]
        public string ClientIp { get; set; }

        /// <summary>
        /// <para>The operating system of the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>windows_&quot;Windows 10 Enterprise&quot; 10.0 (Build 14393)</para>
        /// </summary>
        [NameInMap("ClientOS")]
        [Validation(Required=false)]
        public string ClientOS { get; set; }

        /// <summary>
        /// <para>The client version of the application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0.1-D-20211008.101607</para>
        /// </summary>
        [NameInMap("ClientVersion")]
        [Validation(Required=false)]
        public string ClientVersion { get; set; }

        /// <summary>
        /// <para>The enterprise identifier.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Aliyun123***</para>
        /// </summary>
        [NameInMap("LoginIdentifier")]
        [Validation(Required=false)]
        public string LoginIdentifier { get; set; }

        /// <summary>
        /// <para>The supported logon types.</para>
        /// </summary>
        [NameInMap("SupportTypes")]
        [Validation(Required=false)]
        public List<string> SupportTypes { get; set; }

        /// <summary>
        /// <para>The unique identifier of the client. If you use the Wuying client, you can view this parameter in the About dialog box on the client logon page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2943802884B27030B6759F9132B2****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
