using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NEXTEP.Log;
using NEXTEP.Common.Enumerations;
using NEXTEP.Gateway.Areas.SoftwareUpdates.Models;
using NEXTEP.Gateway.Common.API.SoftwareUpdates;
using NEXTEP.Gateway.Common.Enumerations;

namespace NEXTEP.Gateway.Areas.SoftwareUpdates.Controllers
{
    /// <summary>
    /// MVC API controller for a product
    /// This is a front end to the License Admin API, all calls are to the API go through NEXTEP.Gateway.Common.SoftwareUpdateManagement
    /// </summary>
    [RoutePrefix("softwareupdates/product")]
    public class ProductController : BaseController
    {
        private const string CREATEPRODUCT_VIEW = "~/Areas/SoftwareUpdates/Views/Product/Product.cshtml";

        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.Software_Updates_Access;
            }
        }

        /// <summary>
        /// Displays the page to create a product
        /// </summary>        
        // GET: SoftwareUpdates/Product
        [HttpGet]
        public ActionResult Create()
        {
            Logger.Publish(LogLevel.Informational, $"Product.cshtml accessed by {CurrentUser.UserName}");
            ProductModel product = new ProductModel();
            return View(CREATEPRODUCT_VIEW, product);
        }

        /// <summary>
        /// Displays the page to edit a product
        /// </summary>
        /// <param name="productId">Id of Product</param>
        [HttpGet]
        [Route("edit/{productId}")]
        public ActionResult Edit(int productId)
        {
            Logger.Publish(LogLevel.Informational, $"Edit product {productId} by {CurrentUser.UserName}");
            ProductModel productModel = new ProductModel()
            {
                Mode = ProductModel.EditMode.Update
            };
            productModel.Product = new SoftwareUpdateManagement().GetProduct(productId);
            return View(CREATEPRODUCT_VIEW, productModel);
        }

        /// <summary>
        /// Save a product to the DB
        /// </summary>
        /// <param name="product"></param>
        [HttpPost]
        [Route("save")]
        public ActionResult Save(Product product)
        {
            Logger.Publish(LogLevel.Informational, $"Saving product {product.Id} by {CurrentUser.UserName}");
            ProductModel productModel = new ProductModel();
            productModel.Product = product;
            try
            {
                product.LastChangeUserEmail = this.CurrentUser.LoweredUserName;
                // add product
                new SoftwareUpdateManagement().SaveProduct(product);
            }
            catch(Exception ex)
            {
                productModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = productModel;
            return resp;
        }

        /// <summary>
        /// Saves updates to a product
        /// </summary>
        /// <param name="product">Product being updated</param>
        [HttpPost]
        [Route("update")]
        public ActionResult update(Product product)
        {
            Logger.Publish(LogLevel.Informational, $"Update product {product.Id} by {CurrentUser.UserName}");
            ProductModel productModel = new ProductModel();
            productModel.Product = product;
            try
            {
                product.LastChangeUserEmail = this.CurrentUser.LoweredUserName;
                // add product
                new SoftwareUpdateManagement().UpdateProduct(product);
            }
            catch (Exception ex)
            {
                productModel.ErrorMessage = ex.Message;
            }

            JsonResult resp = new JsonResult();
            resp.Data = productModel;
            return resp;
        }

        protected override void SetControlsForPageRights(PermissionRights rights)
        {
        }
    }
}