// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.PaiStudio20220112.Models
{
    public class ListNodeTypesRequest : TeaModel {
        /// <summary>
        /// <para>The accelerator type, such as CPU or GPU.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GPU</para>
        /// </summary>
        [NameInMap("AcceleratorType")]
        [Validation(Required=false)]
        public string AcceleratorType { get; set; }

        /// <summary>
        /// <para>The GPU type. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A10</para>
        /// </summary>
        [NameInMap("GPUType")]
        [Validation(Required=false)]
        public string GPUType { get; set; }

        /// <summary>
        /// <para>The list of resource node specifications, separated by commas. If this parameter is not specified, a list of machines for all resource node specifications is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.c6.large,ecs.gn7i-c32g1.8xlarge</para>
        /// </summary>
        [NameInMap("NodeTypes")]
        [Validation(Required=false)]
        public string NodeTypes { get; set; }

        /// <summary>
        /// <para>The resource quota ID. You must specify either this parameter or the <c>ResourceGroupIds</c> parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>quota123</para>
        /// </summary>
        [NameInMap("QuotaId")]
        [Validation(Required=false)]
        public string QuotaId { get; set; }

        /// <summary>
        /// <para>The list of resource group IDs, separated by commas. You must specify either this parameter or the <c>QuotaIds</c> parameter. Constraints: The <c>UserId</c> of the specified <c>ResourceGroupId</c> must match the <c>UserId</c> of the request. The types of the specified resource groups must be consistent. The VPCs recorded for the specified resource groups must be consistent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg123,rg456</para>
        /// </summary>
        [NameInMap("ResourceGroupIds")]
        [Validation(Required=false)]
        public string ResourceGroupIds { get; set; }

    }

}
