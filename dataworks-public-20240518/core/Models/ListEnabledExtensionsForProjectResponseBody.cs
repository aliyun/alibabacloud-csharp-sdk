// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListEnabledExtensionsForProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of extensions that take effect under the specified conditions. An empty array is returned if no matches are found.</para>
        /// </summary>
        [NameInMap("Extensions")]
        [Validation(Required=false)]
        public List<ListEnabledExtensionsForProjectResponseBodyExtensions> Extensions { get; set; }
        public class ListEnabledExtensionsForProjectResponseBodyExtensions : TeaModel {
            /// <summary>
            /// <para>The ID of the user who created the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21323672****5500</para>
            /// </summary>
            [NameInMap("CreateUser")]
            [Validation(Required=false)]
            public string CreateUser { get; set; }

            /// <summary>
            /// <para>The unique code of the extension. You can use this value to verify the query results after enabling or disabling the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a12bc3456789426e9f013ab456789def</para>
            /// </summary>
            [NameInMap("ExtensionCode")]
            [Validation(Required=false)]
            public string ExtensionCode { get; set; }

            /// <summary>
            /// <para>The description of the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Checks whether the code complies with team specifications before submitting an SQL file</para>
            /// </summary>
            [NameInMap("ExtensionDesc")]
            [Validation(Required=false)]
            public string ExtensionDesc { get; set; }

            /// <summary>
            /// <para>The name of the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SQL submission specification check</para>
            /// </summary>
            [NameInMap("ExtensionName")]
            [Validation(Required=false)]
            public string ExtensionName { get; set; }

            /// <summary>
            /// <para>The ID of the user who last modified the extension. This field may not be returned if the modifier information is not provided.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21323672****5501</para>
            /// </summary>
            [NameInMap("ModifyUser")]
            [Validation(Required=false)]
            public string ModifyUser { get; set; }

            /// <summary>
            /// <para>The user ID of the extension owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21323672****5500</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The parameter settings of the extension. This field may be absent when querying extensions that apply to an event. To view the settings, call the GetExtension operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>extension.project.disabled=123458</para>
            /// </summary>
            [NameInMap("ParameterSetting")]
            [Validation(Required=false)]
            public string ParameterSetting { get; set; }

            /// <summary>
            /// <para>The ID of the tenant to which the extension belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789012345</para>
            /// </summary>
            [NameInMap("TenantId")]
            [Validation(Required=false)]
            public long? TenantId { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this value when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4BFA702A-9F6B-4ACF-81B5-0E6EF10EE825</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
