// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam20211201.Models
{
    public class CreateApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The application identity type. Default value: application. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>application: application</description></item>
        /// <item><description>agent: agent</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>application</para>
        /// </summary>
        [NameInMap("ApplicationIdentityType")]
        [Validation(Required=false)]
        public string ApplicationIdentityType { get; set; }

        /// <summary>
        /// <para>The application name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ram Account SSO</para>
        /// </summary>
        [NameInMap("ApplicationName")]
        [Validation(Required=false)]
        public string ApplicationName { get; set; }

        /// <summary>
        /// <para>The owner of the application.</para>
        /// </summary>
        [NameInMap("ApplicationOwner")]
        [Validation(Required=false)]
        public CreateApplicationRequestApplicationOwner ApplicationOwner { get; set; }
        public class CreateApplicationRequestApplicationOwner : TeaModel {
            /// <summary>
            /// <para>The list of user group IDs.</para>
            /// </summary>
            [NameInMap("GroupIds")]
            [Validation(Required=false)]
            public List<string> GroupIds { get; set; }

            /// <summary>
            /// <para>The list of user IDs.</para>
            /// </summary>
            [NameInMap("UserIds")]
            [Validation(Required=false)]
            public List<string> UserIds { get; set; }

        }

        /// <summary>
        /// <para>Common scenarios. Valid values: standard and model_service. Default value: standard. Unknown values are processed as standard. The model_service value requires the application identity to be application, the protocol to be oauth2 or m2m, and M2M to be enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("ApplicationSceneType")]
        [Validation(Required=false)]
        public string ApplicationSceneType { get; set; }

        /// <summary>
        /// <para>The source from which the application is created. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>urn:alibaba:idaas:app:source:template: application template</description></item>
        /// <item><description>urn:alibaba:idaas:app:source:standard: standard protocol</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>urn:alibaba:idaas:app:source:standard</para>
        /// </summary>
        [NameInMap("ApplicationSourceType")]
        [Validation(Required=false)]
        public string ApplicationSourceType { get; set; }

        /// <summary>
        /// <para>The ID of the application template. This parameter is required when the ApplicationSourceType parameter is set to urn:alibaba:idaas:app:source:template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apt_ramuser_mjqrsi</para>
        /// </summary>
        [NameInMap("ApplicationTemplateId")]
        [Validation(Required=false)]
        public string ApplicationTemplateId { get; set; }

        /// <summary>
        /// <para>The list of extended fields for the application.</para>
        /// </summary>
        [NameInMap("CustomFields")]
        [Validation(Required=false)]
        public List<CreateApplicationRequestCustomFields> CustomFields { get; set; }
        public class CreateApplicationRequestCustomFields : TeaModel {
            /// <summary>
            /// <para>The identifier of the extended field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agent_type</para>
            /// </summary>
            [NameInMap("FieldName")]
            [Validation(Required=false)]
            public string FieldName { get; set; }

            /// <summary>
            /// <para>The value of the application extension field. If FieldName is set to agentType, valid values are bailian, pai, dify, and volcano. If FieldName is set to agentExternalId, enter the corresponding value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>bailian</para>
            /// </summary>
            [NameInMap("FieldValue")]
            [Validation(Required=false)]
            public string FieldValue { get; set; }

        }

        /// <summary>
        /// <para>The application description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RAM account SSO application</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idaas_ue2jvisn35ea5lmthk2676xxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The URL of the application logo.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://oss.cn-hangzhou.aliyuncs.com/logo.png">https://oss.cn-hangzhou.aliyuncs.com/logo.png</a></para>
        /// </summary>
        [NameInMap("LogoUrl")]
        [Validation(Required=false)]
        public string LogoUrl { get; set; }

        /// <summary>
        /// <para>The single sign-on protocol. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>saml2: SAML 2.0 protocol</description></item>
        /// <item><description>oidc: OpenID Connect protocol</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>saml2</para>
        /// </summary>
        [NameInMap("SsoType")]
        [Validation(Required=false)]
        public string SsoType { get; set; }

    }

}
