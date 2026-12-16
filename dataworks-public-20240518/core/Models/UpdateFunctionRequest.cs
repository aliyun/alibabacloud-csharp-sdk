// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateFunctionRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the UDF.</para>
        /// <remarks>
        /// <para>Notice: This field is of the Long type in SDK versions earlier than 8.0.0 and of the String type in SDK 8.0.0 and later. <b>This change does not affect the normal use of the SDK. The parameter is still returned based on the type defined in the SDK</b>. The type change may cause project compilation failures only when you upgrade the SDK across version 8.0.0. In this case, you must manually correct the data type.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>463497880880954XXXX</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The ID of the DataWorks workspace. You can log on to the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a> and go to the Workspace Management page to view the ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The FlowSpec information that describes the UDF. For more information about the specifications, see <a href="https://github.com/aliyun/dataworks-spec/blob/master/README_zh_CN.md">FlowSpec</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;version&quot;: &quot;1.1.0&quot;,
        ///     &quot;kind&quot;: &quot;Function&quot;,
        ///     &quot;spec&quot;: {
        ///         &quot;functions&quot;: [
        ///             {
        ///                 &quot;name&quot;: &quot;FunctionName&quot;,
        ///                 &quot;script&quot;: {
        ///                     &quot;content&quot;: &quot;{&quot;name&quot;: &quot;FunctionName&quot;, &quot;datasource&quot;: {&quot;type&quot;: &quot;odps&quot;, &quot;name&quot;: &quot;odps_first&quot;}, &quot;runtimeResource&quot;: {&quot;resourceGroup&quot;: &quot;S_res_group_XXXX_XXXX&quot;}}&quot;,
        ///                     &quot;path&quot;: &quot;XXX/OpenAPI/Function/FunctionName&quot;,
        ///                     &quot;runtime&quot;: {
        ///                         &quot;command&quot;: &quot;ODPS_FUNCTION&quot;
        ///                     }
        ///                 },
        ///                 &quot;datasource&quot;: {
        ///                     &quot;name&quot;: &quot;odps_first&quot;,
        ///                     &quot;type&quot;: &quot;odps&quot;
        ///                 },
        ///                 &quot;runtimeResource&quot;: {
        ///                     &quot;resourceGroup&quot;: &quot;S_res_group_XXXX_XXXX&quot;
        ///                 }
        ///             }
        ///         ]
        ///     }
        /// }</para>
        /// </summary>
        [NameInMap("Spec")]
        [Validation(Required=false)]
        public string Spec { get; set; }

    }

}
