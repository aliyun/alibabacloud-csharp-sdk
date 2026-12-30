// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class WebofficeUser : TeaModel {
        /// <summary>
        /// <para>The URL of the profile picture. This field is customizable. You can specify a business-related profile picture URL. The user information is displayed on the WebOffice page.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example.com/?id=user1">http://example.com/?id=user1</a></para>
        /// </summary>
        [NameInMap("Avatar")]
        [Validation(Required=false)]
        public string Avatar { get; set; }

        /// <summary>
        /// <para>The user ID. This field is customizable. You can specify a business-related user ID. The user information is displayed on the WebOffice page. The value consists of letters and digits and cannot exceed 15 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user1</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The username. This field is customizable. You can specify a business-related username. The user information is displayed on the WebOffice page. The naming rules are as follows:</para>
        /// <list type="bullet">
        /// <item><description><para>The value can contain only digits, uppercase and lowercase letters, hyphens (-), underscores (_), plus signs (+), forward slashes (/), equal signs (=), and at signs (@).</para>
        /// </description></item>
        /// <item><description><para>The value cannot exceed 32 characters in length.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>test-user1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
