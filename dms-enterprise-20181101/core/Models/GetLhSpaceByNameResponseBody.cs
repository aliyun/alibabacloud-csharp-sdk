// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetLhSpaceByNameResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The data warehouse development project workspace.</para>
        /// </summary>
        [NameInMap("LakehouseSpace")]
        [Validation(Required=false)]
        public GetLhSpaceByNameResponseBodyLakehouseSpace LakehouseSpace { get; set; }
        public class GetLhSpaceByNameResponseBodyLakehouseSpace : TeaModel {
            /// <summary>
            /// <para>The user ID of the project workspace creator.</para>
            /// 
            /// <b>Example:</b>
            /// <para>51***</para>
            /// </summary>
            [NameInMap("CreatorId")]
            [Validation(Required=false)]
            public string CreatorId { get; set; }

            /// <summary>
            /// <para>The description of the project workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The database ID of the development database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2435****</para>
            /// </summary>
            [NameInMap("DevDbId")]
            [Validation(Required=false)]
            public int? DevDbId { get; set; }

            /// <summary>
            /// <para>The database type. Currently, only the following types are supported:</para>
            /// <list type="bullet">
            /// <item><description><b>14</b>: AnalyticDB for MySQL</description></item>
            /// <item><description><b>18</b>: AnalyticDB for PostgreSQL</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>14</para>
            /// </summary>
            [NameInMap("DwDbType")]
            [Validation(Required=false)]
            public string DwDbType { get; set; }

            /// <summary>
            /// <para>The ID of the project workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>Indicates whether the project workspace is deleted. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The project workspace is deleted.</description></item>
            /// <item><description><b>false</b>: The project workspace is not deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsDeleted")]
            [Validation(Required=false)]
            public bool? IsDeleted { get; set; }

            /// <summary>
            /// <para>The mode of the project workspace. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: simple mode</description></item>
            /// <item><description><b>1</b>: standard mode</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public int? Mode { get; set; }

            /// <summary>
            /// <para>The database ID of the production database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2442****</para>
            /// </summary>
            [NameInMap("ProdDbId")]
            [Validation(Required=false)]
            public int? ProdDbId { get; set; }

            /// <summary>
            /// <para>The project workspace configuration. The following configuration items are supported:</para>
            /// <list type="bullet">
            /// <item><description><b>skipManualRunCheck</b>: Skips security rule checks for trial runs.</description></item>
            /// <item><description><b>skipPublishApprove</b>: Skips approval for publishing and O&amp;M operations.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;skipManualRunCheck&quot;:true,&quot;skipPublishApprove&quot;:true}</para>
            /// </summary>
            [NameInMap("SpaceConfig")]
            [Validation(Required=false)]
            public string SpaceConfig { get; set; }

            /// <summary>
            /// <para>The name of the project workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_space</para>
            /// </summary>
            [NameInMap("SpaceName")]
            [Validation(Required=false)]
            public string SpaceName { get; set; }

            /// <summary>
            /// <para>The tenant ID of the project workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3***</para>
            /// </summary>
            [NameInMap("TenantId")]
            [Validation(Required=false)]
            public string TenantId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FE8CA4A8-AB2D-55B7-BD30-01A4609F40D8</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.</description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
